# Railstar Simulator — Unity 3D

A separate native Unity 3D Android game prototype. The existing Godot project in `game/` is untouched.

## Prototype scope
- Procedurally generated WAP-7-inspired locomotive and passenger coaches
- Railway track, sleepers, ballast, overhead catenary, rural scenery
- Follow camera and basic train throttle/brake simulation
- Keyboard controls for desktop testing and on-screen touch controls for Android
- Landscape orientation, full-screen, Android minimum API 29 (Android 10)

## Open and run
1. Install **Unity 6 (6000.0 LTS)** using Unity Hub. Add **Android Build Support**, Android SDK & NDK Tools, and OpenJDK modules.
2. In Unity Hub choose **Add > Add project from disk** and select this `UnityProject` folder.
3. Wait for scripts to compile.
4. In Unity open **Railstar > Create Demo Scene** from the top menu. This generates and opens `Assets/Scenes/RailstarDemo.unity` and registers it in Build Settings.
5. Press Play to test. Desktop: W / Up = throttle, S / Down = brake, C = camera view.
6. For APK: switch platform to Android in Build Settings, set package ID to `com.railstar.simulator`, then Build.

## Important
This is the first playable foundation, not a finished Indian Train Simulator. Models and scenery are procedural blockout assets; production-quality rolling stock, route assets, sound, signalling, save system and performance tuning are later milestones. An APK is not included in this source commit; it must be built with Unity and Android Build Support installed.
