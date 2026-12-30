// Local VIVE adaptation of HapticsTweaker (MIT, see LICENSE.txt)
using IPA;
using HarmonyLib;
using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BeatSaber.Haptics;
using UnityEngine.XR;
namespace HapticsTweakerVive {
[Plugin(RuntimeOptions.SingleStartInit)]
public class Plugin {
    static float percent;
    static readonly FieldInfo strength = AccessTools.Field(typeof(HapticPresetSO), "_strength");
    [Init] public Plugin() {}
    [OnStart] public void Start() {
        if (File.ReadAllText("BeatSaberVersion.txt").Trim() != "1.47.0_38915") return;
        if (!float.TryParse(File.ReadAllText("UserData/HapticsTweakerVive.txt").Trim(), System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out percent)
            || float.IsNaN(percent) || percent < 0 || percent > 35 || strength == null) throw new InvalidDataException();
        percent=Math.Min(percent,30f);
        var h = new Harmony("local.hapticstweakervive");
        var patch = new HarmonyMethod(typeof(Plugin), "Replace");
        try {
            h.Patch(AccessTools.Method(typeof(SaberClashEffect),"LateUpdate"), transpiler:patch);
            h.Patch(AccessTools.Method(typeof(ObstacleSaberSparkleEffectManager),"Update"), transpiler:patch);
            h.Patch(AccessTools.Method(typeof(NoteCutHapticEffect),"HitNote"), transpiler:patch);
            h.Patch(AccessTools.Method(AccessTools.TypeByName("BeatSaber.Haptics.RumbleHapticFeedbackPlayer"),"UpdateRumbles"),transpiler:new HarmonyMethod(typeof(Plugin),"Idle"));
            h.Patch(AccessTools.DeclaredMethod(AccessTools.TypeByName("VRUIControls.VRInputModule"),"HandlePointerExitAndEnter"),transpiler:patch);
            foreach(string pair in new[]{"SliderHapticFeedbackInteractionEffect.Vibrate","ArcAndObstacleHapticEffectManager.UpdateHaptic","HeadInObstacleHapticEffect.Update","HeadsetHapticSettingsSampleController.Update"}) {
                string[] parts=pair.Split('.');
                h.Patch(AccessTools.DeclaredMethod(AccessTools.TypeByName(parts[0]),parts[1]),transpiler:patch);
            }
            h.Patch(AccessTools.Method(AccessTools.TypeByName("BeatSaber.Haptics.DefaultHapticImpulseTransmitter"),"TriggerHapticPulse"),prefix:new HarmonyMethod(typeof(Plugin),"Cap"));
        } catch { h.UnpatchSelf(); throw; }
    }
    public static IEnumerable<CodeInstruction> Replace(IEnumerable<CodeInstruction> instructions, MethodBase original) {
        var play = AccessTools.Method(typeof(HapticFeedbackManager),"PlayHapticFeedback",new Type[]{typeof(XRNode),typeof(HapticPresetSO)});
        int hits=0;
        foreach(var i in instructions) {
            if(i.Calls(play)) {
                hits++;
                i.opcode=OpCodes.Call;
                bool note=original.DeclaringType==typeof(NoteCutHapticEffect);
                if(note) yield return new CodeInstruction(OpCodes.Ldarg_2);
                i.operand=AccessTools.Method(typeof(Plugin),note?"Note":original.Name=="HandlePointerExitAndEnter"?"Hover":"Collision");
            }
            yield return i;
        }
        if(hits != (original.DeclaringType==typeof(SaberClashEffect)?2:1)) throw new InvalidProgramException();
    }
    static readonly HashSet<XRNode> contacts = new HashSet<XRNode>();
    static readonly FieldInfo duration=AccessTools.Field(typeof(HapticPresetSO),"_duration");
    static readonly HashSet<XRNode> menu = new HashSet<XRNode>();
    public static void Hover(HapticFeedbackManager manager, XRNode hand, HapticPresetSO preset) {
        if(preset==null || !manager.hapticFeedbackEnabled) return;
        contacts.Remove(hand);
        menu.Add(hand);
        object old=duration.GetValue(preset);
        try {
            duration.SetValue(preset,0.025f);
            PlayAt(manager,hand,preset,0.05f);
        } finally { duration.SetValue(preset,old); }
    }
    public static void Cap(ref float __0) { __0=Math.Min(__0,0.30f); }
    static void PlayAt(HapticFeedbackManager manager, XRNode hand, HapticPresetSO preset, float value) {
        if(preset==null) return;
        object old=strength.GetValue(preset);
        try {
            strength.SetValue(preset,value);
            manager.PlayHapticFeedback(hand,preset);
        } finally { strength.SetValue(preset,old); }
    }
    public static void Note(HapticFeedbackManager manager, XRNode hand, HapticPresetSO preset, int type) {
        contacts.Remove(hand);
        menu.Remove(hand);
        if(type>=5 && type<=7) {
            contacts.Add(hand);
            PlayAt(manager,hand,preset,0.25f);
            return;
        }
        PlayAt(manager,hand,preset,(type==3 || type==4) ? 0.30f : 0.25f);
    }
    public static IEnumerable<CodeInstruction> Idle(IEnumerable<CodeInstruction> instructions) {
        int hits=0;
        foreach(var i in instructions) {
            MethodInfo m=i.operand as MethodInfo;
            if(m!=null && m.Name=="StopHaptics" && m.DeclaringType.Name=="IVRPlatformHelper") {
                hits++;
                i.opcode=OpCodes.Call;
                i.operand=AccessTools.Method(typeof(Plugin),"Stop");
            }
            yield return i;
        }
        if(hits!=1) throw new InvalidProgramException();
    }
    public static void Stop(IVRPlatformHelper helper, XRNode hand) {
        // 1.47 sends finite 16.7 ms contact pulses. Let those expire naturally.
        if(menu.Contains(hand)) return;
        if(!contacts.Contains(hand)) { helper.StopHaptics(hand); return; }
    }
    public static void Collision(HapticFeedbackManager manager, XRNode hand, HapticPresetSO preset) {
        if(percent==0 || preset==null) return;
        menu.Remove(hand);
        contacts.Add(hand);
        // The game reads strength synchronously. Restore even on exceptions.
        object old=strength.GetValue(preset);
        try {
            strength.SetValue(preset,percent/100f);
            manager.PlayHapticFeedback(hand,preset);
        } finally { strength.SetValue(preset,old); }
    }
}
}





