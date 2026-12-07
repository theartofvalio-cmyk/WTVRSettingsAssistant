# War Thunder VR Assistant

Windows companion app for War Thunder pilots using VR, HOTAS, and rudder pedals. Version **2.0.16**.

**[Website and setup guide](https://wtvrassistant.com/)** · **[Download the latest Windows release](https://github.com/theartofvalio-cmyk/WTVRSettingsAssistant/releases/latest)**

## What it does

- **Neck Assistant** adjusts VR head movement through OpenXR, VDXR, or SteamVR for more comfortable rearward viewing. Simple mode can unlock rotation speeds up to 300%; Advanced mode accepts an exact speed from 1% to 300%.
- **KeyBind Assistant** maps keyboard, mouse, and HOTAS inputs, including up to 128 physical controller buttons, action sequences that repeat while held, physical two-position switches, Hover UP/Down controls, and a scoreboard cursor correction.
- **Axis mapping** routes physical HOTAS and pedal axes through vJoy with inversion and pitch, roll, and yaw response curves.
- **Aircraft profiles** are created as you fly using local War Thunder telemetry. The app switches to the detected aircraft's profile automatically. You can also add and customize profiles before flying them. A profile left on **Default** uses shared axis settings; **Custom** stores aircraft-specific mapping and curves.
- **Monitor and VR profiles** let you manage separate graphics and control setups.

For axis mapping, select the vJoy axes in War Thunder and restore the game's axis tuning to default so the app's curves are applied once. Bind trim in War Thunder itself where the aircraft supports it. The [website](https://wtvrassistant.com/) has setup details.

**Flight Assistant and external Virtual Trim were removed in v2.0.16.** Old trim bindings and saved offsets cannot change flight output. This change addresses the identified flight-control and trim concerns; it does not mean Gaijin approved the entire app or every remaining feature. The project is unaffiliated with Gaijin Entertainment.

## Install

1. Download the ZIP from the [latest release](https://github.com/theartofvalio-cmyk/WTVRSettingsAssistant/releases/latest).
2. Extract the whole ZIP to a writable folder. Keep the executable, DLLs, `Drivers`, and `Licenses` together.
3. Run `WTVRSettingsAssistant.exe`. The app checks for and installs newer releases automatically while preserving local settings and profiles.

The app targets Windows x86 and uses the [vJoy driver](https://github.com/shauleiz/vJoy) for virtual axis output. The release includes the vJoy setup program in `Drivers/vJoy`.

## Build from source

Install the .NET 10 SDK on Windows, then run `Build.cmd` from this repository root, or open `WTVRSettingsAssistant.sln` in Visual Studio. The publish output is written to `Builds/WTAssistant`. The source includes third-party license notices under `WTAssistant/ThirdParty`.

## License and attribution

See the license files in this repository and the third-party notices in the release. War Thunder names and imagery belong to their respective owners.
