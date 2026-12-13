# Replacing the Jadui Mobile Character Model

Because no reference image file was attached to the prompt, `JaduiCharacterBuilder.cs` currently builds a matching 3D cartoon placeholder of **Jadui Mobile** with:
- Blue magical smartphone-shaped body & glowing cyan trim
- Friendly smiling face and big expressive blinking eyes on the front screen
- Mechanical arms & legs with articulated shoulder/elbow/hip/knee joints
- White cartoon gloves
- Red, white, and blue sneakers

## How to Replace with Your Reference 3D Model (.FBX / .GLB)

1. Copy your 3D character file (e.g. `JaduiMobileHero.fbx`) and textures into `Assets/Models/`.
2. Drag your `.fbx` into Unity and create a Prefab from it.
3. Open `Assets/Prefabs/JaduiMobilePlayer.prefab` (or select `JaduiMobilePlayer` in `OpenWorld.unity`).
4. On the `JaduiCharacterBuilder` component in the Inspector, assign your Prefab to **Custom Reference Model Prefab**.
5. Remove or disable `JaduiVisualRoot` if already generated—on next Play, `JaduiCharacterBuilder` will automatically instantiate your custom model as the visual hero while keeping all `PlayerController`, physics, camera, and vehicle enter/exit systems intact!
6. (Optional) If your custom model has an `Animator` with `Speed`, `IsGrounded`, and `IsRunning` parameters, hook them inside `JaduiCharacterBuilder.AnimateCharacter()`.
