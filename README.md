# Beat Saber vibration fix for HTC VIVE Wand 2.0

Do you feel a loud buzz when your sabers touch, then no vibration on the next note? **HapticsTweaker Vive** is a potential fix for missing controller feedback after saber clashes or wall contact in Beat Saber on PC VR. It also reduces excessive rumble without turning off note feedback.

**[Download v1.5.1 for Windows](https://github.com/TheSomeoneGamerVR/Beat-Saber-Vive-Wand-Vibration-Fix/releases/download/v1.5.1/HapticsTweakerVive-1.5.1.zip)** · [Test results and limitations](FINDINGS.md) · [AI troubleshooting prompt](AI-TUNING.md)

Tuned for **HTC VIVE Wand 2.0** with VIVE Pro 2, Lighthouse tracking and SteamVR as the OpenXR runtime. **All other controllers are experimental.** There is no hardware filter. This unofficial plugin affects whichever controllers the game uses.

## Is this the problem you have?

- Menus and most cuts feel fine until crossing sabers makes both hands buzz for 0.2–0.3 seconds and go quiet for 1–2 seconds.
- Brushing a wall with one saber affects only that hand. The next contact or first note cut can feel silent.
- If tracking also disappears or vibration is missing in every game, check the controller and runtime first. This mod only changes Beat Saber.

One tester reported consistent feedback with v1.4. Version 1.5.1 lowers all four defaults by five percentage points. Timing is unchanged. Independent testing is welcome.

## Compatibility

Requires the Steam PC build with BeatSaberVersion.txt equal to 1.47.0_38915 and [BSIPA](https://github.com/bsmg/BeatSaber-IPA-Reloaded/releases/tag/4.3.8) (tested with 4.3.8 x64). Other builds skip the patches. No standalone Quest support. No controller detection, so the changes apply to other controllers in the same installation too. Test without other haptics mods.

## Install and remove

1. Exit the game. Check the build number and install BSIPA separately if needed.
2. From the release ZIP (not GitHub's automatic source archive), copy Plugins/HapticsTweakerVive.dll and UserData/HapticsTweakerVive.txt into the matching folders beside Beat Saber.exe. Back up existing copies first. Both files are required. Do not replace entire folders.
3. Launch and check Logs/_latest.log for HapticsTweaker Vive 1.5.1. A loader entry alone does not verify the build check.
4. To uninstall, close the game and remove only those two files, restoring any previous copies. Leave shared loader files alone.

## Behavior

The plugin lets short contact and hover pulses expire naturally by skipping repeated idle stops per hand until a discrete non-arc cut. It keeps the game scheduler and caps the default XR transmitter at 30%. These are requested amplitudes. Perceived intensity varies by device.

| Effect | Strength |
| --- | ---: |
| Menu hover (25 ms) | 5% |
| Correct hits, chains and arc endpoint cuts | 25% |
| Wrong color, wrong direction and bombs | 30% |
| Saber clash, saber or head in a wall, sustained arcs and headset sample | 15% |

Chain heads, chain links and arc endpoint cuts use 25%. Misses without a game event stay silent. Gameplay durations are unchanged. Percentages are absolute requested amplitudes.

Only the last row is configurable. Upgrading from 1.5.0? Replace the text file too to get 15% contact strength. Legacy values above 30 through 35 are capped at 30%. With the game closed, enter a number from 0 to 30 in UserData/HapticsTweakerVive.txt using a decimal point and no percent sign. Zero disables those effects. Restart to apply.

## Help test

Try both hands in the menu before a song, then repeated saber clashes, an immediate cut on each hand, wall contact and another cut. Report headset, controller, runtime, game build, other haptics mods and which hand lost feedback for how long. Avoid posting personal paths or full logs.

## Build from source

With the game and BSIPA installed, run the following from this source folder in Windows PowerShell, substituting the game directory.

    .\Build.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\Beat Saber'

The script compiles into bin and does not change the game. Create the contact settings file as described above. The release ZIP includes the default file.

## Credits

Based on the MIT-licensed work of BlqzingIce and contributors to [BlqzingIce/HapticsTweaker](https://github.com/BlqzingIce/HapticsTweaker), with AI-assisted development. See LICENSE.txt for the MIT notice. fruitsnoots' [FrameHapticsFix](https://github.com/fruitsnoots/FrameHapticsFix) and kinsi55's [Tweaks55](https://github.com/kinsi55/BeatSaber_Tweaks55) were references. Thanks to the [BSIPA maintainers](https://github.com/bsmg/BeatSaber-IPA-Reloaded) and [Harmony](https://github.com/pardeike/Harmony) for the loader and patching tools. No game files or third-party loader binaries are distributed.
