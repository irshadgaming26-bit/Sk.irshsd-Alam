# JADUI MOBILE LIFE — Complete Unity 3D Android Project Setup Guide

## 1. Opening the Project in Unity
1. Install **Unity 2022.3 LTS** (or **Unity 6 / 2023.2+**) with **Android Build Support** (SDK, NDK, OpenJDK).
2. Open Unity Hub -> **Add** -> select the root folder containing `Assets/`, `Packages/`, and `ProjectSettings/`.
3. Wait for Unity to compile all C# scripts in `Assets/Scripts/` and `Assets/Editor/`.

## 2. One-Click Scene, Prefab & Android Setup
1. In the Unity top menu bar, click:
   **Tools -> JADUI MOBILE LIFE -> Generate Complete Project (Scenes, Prefabs & Android Settings)**
2. This automatically:
   - Creates `Assets/Scenes/MainMenu.unity`, `Assets/Scenes/Loading.unity`, and `Assets/Scenes/OpenWorld.unity`.
   - Registers all 3 scenes in **File -> Build Settings**.
   - Generates `JaduiMobilePlayer.prefab`, all 6 `Vehicle_*.prefab` prefabs, `RoyalMansionEstate.prefab`, and cartoon materials in `Assets/Materials/`.
   - Configures Android Player Settings for **Landscape-only**, **Fullscreen Immersive Mode**, **Render Outside Safe Area**, **IL2CPP + ARM64**, and **Min SDK 24**.

## 3. Testing in Unity Editor
1. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
2. Set the **Game** window aspect ratio to **16:9 Landscape** (or `1920x1080`).
3. Controls in Editor:
   - **Touch UI**: Click/drag the virtual joystick & touch buttons directly, or use keyboard:
   - **WASD / Arrow Keys**: Move / Drive
   - **Right Mouse Drag**: Rotate Camera
   - **Space**: Jump / Brake
   - **Left Shift**: Run
   - **E**: Interact (Shop, Petrol Station, Garage)
   - **F**: Enter / Exit nearby Vehicle

## 4. Exporting the Android APK
1. Go to **File -> Build Settings**.
2. Select **Android** and click **Switch Platform**.
3. Verify `MainMenu`, `Loading`, and `OpenWorld` are checked in **Scenes In Build**.
4. Confirm in **Player Settings -> Android**:
   - **Orientation**: Auto Rotation with **Landscape Left** & **Landscape Right** checked (Portrait & Portrait Upside Down unchecked).
   - **Resolution and Presentation**: **Start in Fullscreen** = Checked, **Render outside safe area** = Checked.
5. Click **Build** (or **Build and Run** with USB Debugging enabled on your Android phone) to generate `JaduiMobileLife.apk`.

## 5. Replacing the Jadui Mobile Character Placeholder
See `Assets/Models/REPLACE_CHARACTER_GUIDE.md` for instructions on swapping in your custom `.fbx` / `.glb` hero model.
