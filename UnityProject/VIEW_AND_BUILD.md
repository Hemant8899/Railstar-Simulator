# View and build Railstar Simulator

## Open the 3D prototype on a computer

1. Download the branch ZIP: https://github.com/Hemant8899/Railstar-Simulator/archive/refs/heads/unity3d-prototype.zip
2. Extract the ZIP.
3. Install Unity Hub and Unity Editor 6000.0.36f1 (Unity 6.0).
4. In Unity Hub choose **Add > Add project from disk** and select the extracted `UnityProject` folder (not the repository root).
5. Open the project and wait for Unity to finish importing assets.
6. In the Unity Editor choose **Railstar > Create Demo Scene**.
7. Open `Assets/Scenes/RailstarDemo.unity` if it is not already open.
8. Press the **Play** button to see the train and route in the Game view.

## Android APK

1. In Unity Hub, install the Android Build Support module, including Android SDK & NDK Tools and OpenJDK.
2. In Unity open **File > Build Profiles**, select **Android**, and choose **Switch Platform**.
3. Confirm `Assets/Scenes/RailstarDemo.unity` is included in the build scene list.
4. Choose **Build** and save the APK.
5. Copy the APK to an Android 10+ phone and install it. Allow installation from that file source if Android asks.

## Important status

This branch contains the Unity project source and a procedural scene builder. The scene is generated inside the Unity Editor. No Unity editor build, device test, or APK export has been run yet, so an APK is not available from this repository at this point.

The Mumbai Central–New Delhi route uses published scheduled-halt distances for train 12951. The full distance is represented in a compressed playable 3D scale; it is not a 1:1 kilometre-long virtual world. Non-stop intermediate stations and exact track curves/elevation still need route-data and 3D modelling work.
