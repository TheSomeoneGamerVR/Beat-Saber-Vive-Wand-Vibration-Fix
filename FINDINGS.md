# Why the first cut after a saber clash can feel silent

## What changed on one VIVE Wand 2.0 setup

The baseline was Beat Saber 1.47.0_38915 on Windows, VIVE Pro 2, Lighthouse, VIVE Console and SteamVR OpenXR. Normal cuts generally worked. Touching sabers produced a loud burst followed by a brief blackout on both hands. A wall affected just the contacting hand.

| Experiment | Observation |
| --- | --- |
| Lower clash and wall requests to 10% | Sustained contact worked. Separating and touching again could still fail. The first cut could feel silent, then that hand recovered while the other remained quiet. |
| Let finite pulses expire per hand and halve normal hit strength | The tester reported improved in-song feedback. Some initial menu hovers still failed. |
| Direct 20 ms menu impulse, then game-scheduled 25 ms hover | The direct approach still had startup trouble. The scheduled version worked in subsequent testing. |
| v1.4 with 15% hover, 30% hits, 35% mistakes, 22.5% sustained effects | The tester reported working feedback. A diagnostic build recorded all four amplitudes. |
| v1.5.0 defaults | 10% hover, 30% hits, 35% mistakes, 20% sustained effects. Same timing. No custom logging. Startup verified. |
| v1.5.1 defaults | 5% hover, 25% successful hits, 30% mistakes and bombs, 15% sustained effects. Timing unchanged. |

## What the code tells us

In this build, RumbleHapticFeedbackPlayer.UpdateRumbles selects the strongest active effect per hand. Continuous effects refresh a roughly 16.67 ms request each active frame. Discrete effects can be resubmitted with the time remaining. An idle hand in the rumble table receives repeated StopHaptics calls. The default transmitter forwards impulses and stops to Unity XR.

The mod changes individual game call sites, temporarily sets preset strength and restores it in finally. It also changes hover duration to 25 ms. After hover, contact or an arc endpoint it skips the scheduler's idle stop for that hand. The next non-arc cut event for that hand clears this state. Other game stop paths remain intact. State can persist across scene changes until another event. A controller that ignores finite durations could behave differently. Stop testing if vibration sticks.

**Working hypothesis:** repeated stops, impulse timing and strength interact with the controller or runtime. Lowering intensity alone did not resolve the repeat-contact problem. Several variables changed together. We did not isolate a firmware fault, prove actuator protection, or establish an OpenXR bug.

## Reading the measurements

The v1.4 sample covered 160 state changes, not every frame or the entire session. Devices reported valid. Correct cuts, chain hits and arc endpoints showed 30%, bad cuts 35%, contact 22.5% and hover 15%. No separate bomb sample was captured. The latest request label sometimes differed from the winning pulse. Twice a 35% mistake pulse still had about 7 or 42 ms left as a correct cut arrived, then output returned to 30%.

Unity returned false even during felt feedback. Neither return value nor device validity measures motor output. LIV capture errors also appeared during working sessions. We found no evidence linking them to the dropout.

## Related work

[HapticsTweaker](https://github.com/BlqzingIce/HapticsTweaker) inspired the preset controls. [Rumbler](https://github.com/marekp0/Rumbler) offers extensive vibration customization. [FrameHapticsFix](https://github.com/fruitsnoots/FrameHapticsFix) changes scheduling and Knuckles handling. [VibrationFixPlugin](https://github.com/artemiswkearney/VibrationFixPlugin) addresses endless wall vibration. This project targets brief post-contact silence on VIVE wands while keeping the game's effect selection. Test these approaches separately.
