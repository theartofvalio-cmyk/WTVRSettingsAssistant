# WT VR Assistant v2.0.16

## Removed controls

- Flight Assistant no longer generates pitch, roll, or rudder corrections from flight telemetry.
- External Virtual Trim, including Store Trim, manual offsets, and held trim buttons, no longer changes vJoy flight-axis output.
- Saved trim bindings and Flight Assistant flags from older aircraft profiles are ignored and omitted when the profile is saved again.

## Available controls

Physical HOTAS and pedal axis mapping, inversion, response curves, and aircraft profiles remain. Players should bind trim in War Thunder itself so the game determines which controls each aircraft supports.

The app shows a one-time notice explaining this change after the update. The notice links to Gaijin's public Terms of Service. This release does not claim Gaijin approved the entire app or every remaining feature. Gaijin's private correspondence is not included in the release.

## Release checks

- Build the Windows x86 self-contained package with `dotnet publish` or `Build.cmd`.
- Run `WTVRSettingsAssistant.exe --self-test` and confirm zero failures.
- Run `Tests/KeyboardTrim.Tests` to confirm old bindings cannot restore virtual trim.
- Confirm the ZIP has the executable, two native DLLs, driver files, and license, with no `Settings` folder.
- Publish the ZIP as `WTVRSettingsAssistant-v2.0.16.zip` under tag `v2.0.16`. The existing updater selects a newer GitHub release with this naming pattern and checks the packaged executable's file version.
