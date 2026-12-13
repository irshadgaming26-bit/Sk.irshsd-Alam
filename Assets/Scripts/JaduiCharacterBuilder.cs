using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Builds the 3D cartoon "JADUI MOBILE" hero character:
    /// - Blue magical smartphone-shaped body
    /// - Friendly smiling face with big expressive eyes on the screen
    /// - Mechanical arms & legs
    /// - White cartoon gloves
    /// - Red, white, and blue sneakers
    ///
    /// Includes named pivot transforms for procedural animation AND a clean CustomModelSlot
    /// so you can drop in your own .FBX / .GLB character mesh anytime.
    /// </summary>
    public class JaduiCharacterBuilder : MonoBehaviour
    {
        [Header("Animated Pivots (Auto-Populated)")]
        public Transform visualRoot;
        public Transform bodyTransform;
        public Transform leftArmPivot;
        public Transform rightArmPivot;
        public Transform leftLegPivot;
        public Transform rightLegPivot;
        public Transform leftEyeTransform;
        public Transform rightEyeTransform;
        public Transform magicGemTransform;

        [Header("Optional Custom Reference Model Override")]
        [Tooltip("Assign your imported FBX/Prefab here to replace the placeholder smartphone mesh.")]
        public GameObject customReferenceModelPrefab;

        private float _blinkTimer;
        private bool _isBlinking;

        public void BuildIfNeeded()
        {
            if (visualRoot != null) return;

            Transform existing = transform.Find("JaduiVisualRoot");
            if (existing != null)
            {
                visualRoot = existing;
                CachePivots();
                return;
            }

            visualRoot = new GameObject("JaduiVisualRoot").transform;
            visualRoot.SetParent(transform, false);

            if (customReferenceModelPrefab != null)
            {
                GameObject customObj = Instantiate(customReferenceModelPrefab, visualRoot);
                customObj.name = "CustomJaduiModel";
                return;
            }

            BuildPlaceholderJaduiMobile();
        }

        private void BuildPlaceholderJaduiMobile()
        {
            Material bluePhoneMat = CartoonMaterialLibrary.GetSolid("JaduiBlueBody", new Color(0.11f, 0.50f, 0.96f), 0.72f, 0.2f);
            Material cyanTrimMat = CartoonMaterialLibrary.GetEmissive("JaduiMagicTrim", new Color(0.22f, 0.78f, 1f), new Color(0.12f, 0.52f, 0.95f) * 0.7f);
            Material screenMat = CartoonMaterialLibrary.GetSolid("JaduiScreenDark", new Color(0.06f, 0.11f, 0.24f), 0.9f, 0.1f);
            Material metalLimbMat = CartoonMaterialLibrary.GetSolid("JaduiMechLimb", new Color(0.70f, 0.78f, 0.88f), 0.65f, 0.55f);
            Material jointBlueMat = CartoonMaterialLibrary.GetSolid("JaduiJointBlue", new Color(0.16f, 0.42f, 0.82f), 0.5f, 0.3f);
            Material whiteGloveMat = CartoonMaterialLibrary.GetSolid("JaduiWhiteGlove", new Color(0.97f, 0.98f, 1f), 0.4f, 0.05f);
            Material sneakerRedMat = CartoonMaterialLibrary.GetSolid("SneakerRed", new Color(0.92f, 0.18f, 0.22f), 0.45f, 0.05f);
            Material sneakerBlueMat = CartoonMaterialLibrary.GetSolid("SneakerBlue", new Color(0.12f, 0.38f, 0.90f), 0.45f, 0.05f);
            Material scleraWhiteMat = CartoonMaterialLibrary.GetEmissive("EyeWhite", Color.white, new Color(0.25f, 0.25f, 0.3f));
            Material irisBlueMat = CartoonMaterialLibrary.GetSolid("IrisBlue", new Color(0.08f, 0.45f, 0.95f), 0.8f, 0.1f);
            Material pupilBlackMat = CartoonMaterialLibrary.GetSolid("PupilBlack", new Color(0.04f, 0.05f, 0.08f), 0.9f, 0.1f);
            Material cheekPinkMat = CartoonMaterialLibrary.GetEmissive("CheekPink", new Color(1f, 0.48f, 0.58f), new Color(0.45f, 0.12f, 0.18f));
            Material smileWhiteMat = CartoonMaterialLibrary.GetEmissive("SmileWhite", Color.white, new Color(0.2f, 0.25f, 0.3f));

            // 1. Smartphone Body Root (centered around y = 1.05)
            GameObject bodyGo = new GameObject("SmartphoneBody");
            bodyGo.transform.SetParent(visualRoot, false);
            bodyGo.transform.localPosition = new Vector3(0f, 1.08f, 0f);
            bodyTransform = bodyGo.transform;

            // Main Blue Chassis
            CreatePart("ChassisMain", bodyTransform, PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(0.68f, 1.12f, 0.16f), bluePhoneMat);
            // Rounded top/bottom bumper caps for friendly cartoon phone silhouette
            CreatePart("ChassisTopCap", bodyTransform, PrimitiveType.Capsule, new Vector3(0f, 0.52f, 0f), new Vector3(0.17f, 0.32f, 0.17f), bluePhoneMat, Quaternion.Euler(0, 0, 90));
            CreatePart("ChassisBottomCap", bodyTransform, PrimitiveType.Capsule, new Vector3(0f, -0.52f, 0f), new Vector3(0.17f, 0.32f, 0.17f), bluePhoneMat, Quaternion.Euler(0, 0, 90));

            // Glowing Cyan Magical Side Bezel Strips
            CreatePart("MagicBezelLeft", bodyTransform, PrimitiveType.Cube, new Vector3(-0.345f, 0f, 0f), new Vector3(0.03f, 0.96f, 0.12f), cyanTrimMat);
            CreatePart("MagicBezelRight", bodyTransform, PrimitiveType.Cube, new Vector3(0.345f, 0f, 0f), new Vector3(0.03f, 0.96f, 0.12f), cyanTrimMat);

            // Top Magical Crown / Antenna Gem
            GameObject gemGo = CreatePart("MagicGem", bodyTransform, PrimitiveType.Sphere, new Vector3(0f, 0.67f, 0f), new Vector3(0.14f, 0.14f, 0.14f), cyanTrimMat);
            magicGemTransform = gemGo.transform;
            CreatePart("MagicGemStem", bodyTransform, PrimitiveType.Cylinder, new Vector3(0f, 0.59f, 0f), new Vector3(0.05f, 0.06f, 0.05f), metalLimbMat);

            // Front Screen Panel (+Z is forward facing!)
            CreatePart("FrontScreen", bodyTransform, PrimitiveType.Cube, new Vector3(0f, 0.01f, 0.075f), new Vector3(0.58f, 0.96f, 0.03f), screenMat);
            // Speaker notch at top of screen
            CreatePart("SpeakerBar", bodyTransform, PrimitiveType.Cube, new Vector3(0f, 0.44f, 0.092f), new Vector3(0.16f, 0.025f, 0.015f), cyanTrimMat);

            // Rear Camera Bump (-Z back side visible to third-person camera!)
            CreatePart("BackCameraModule", bodyTransform, PrimitiveType.Cube, new Vector3(-0.15f, 0.32f, -0.09f), new Vector3(0.22f, 0.26f, 0.035f), screenMat);
            CreatePart("CameraLens1", bodyTransform, PrimitiveType.Cylinder, new Vector3(-0.19f, 0.37f, -0.105f), new Vector3(0.075f, 0.015f, 0.075f), cyanTrimMat, Quaternion.Euler(90, 0, 0));
            CreatePart("CameraLens2", bodyTransform, PrimitiveType.Cylinder, new Vector3(-0.11f, 0.27f, -0.105f), new Vector3(0.075f, 0.015f, 0.075f), cyanTrimMat, Quaternion.Euler(90, 0, 0));
            // Glowing Magic Star Emblem on the back so third-person view looks iconic!
            CreatePart("BackMagicEmblem", bodyTransform, PrimitiveType.Cube, new Vector3(0f, -0.04f, -0.085f), new Vector3(0.18f, 0.18f, 0.02f), cyanTrimMat, Quaternion.Euler(0, 0, 45));

            // 2. Expressive Face on Front Screen (+Z)
            leftEyeTransform = BuildEye("LeftEye", new Vector3(-0.13f, 0.15f, 0.092f), scleraWhiteMat, irisBlueMat, pupilBlackMat).transform;
            rightEyeTransform = BuildEye("RightEye", new Vector3(0.13f, 0.15f, 0.092f), scleraWhiteMat, irisBlueMat, pupilBlackMat).transform;

            // Rosy cheeks
            CreatePart("LeftCheek", bodyTransform, PrimitiveType.Sphere, new Vector3(-0.20f, -0.01f, 0.092f), new Vector3(0.09f, 0.055f, 0.02f), cheekPinkMat);
            CreatePart("RightCheek", bodyTransform, PrimitiveType.Sphere, new Vector3(0.20f, -0.01f, 0.092f), new Vector3(0.09f, 0.055f, 0.02f), cheekPinkMat);

            // Friendly Smiling Mouth (curved 5-segment smile)
            GameObject smileRoot = new GameObject("SmilingMouth");
            smileRoot.transform.SetParent(bodyTransform, false);
            smileRoot.transform.localPosition = new Vector3(0f, -0.11f, 0.094f);
            CreatePart("SmileCenter", smileRoot.transform, PrimitiveType.Cube, new Vector3(0f, -0.02f, 0f), new Vector3(0.14f, 0.038f, 0.02f), smileWhiteMat);
            CreatePart("SmileLeft", smileRoot.transform, PrimitiveType.Cube, new Vector3(-0.085f, 0.005f, 0f), new Vector3(0.07f, 0.036f, 0.02f), smileWhiteMat, Quaternion.Euler(0, 0, -28));
            CreatePart("SmileRight", smileRoot.transform, PrimitiveType.Cube, new Vector3(0.085f, 0.005f, 0f), new Vector3(0.07f, 0.036f, 0.02f), smileWhiteMat, Quaternion.Euler(0, 0, 28));

            // 3. Mechanical Arms + White Gloves
            leftArmPivot = BuildArm("LeftArmPivot", new Vector3(-0.40f, 1.14f, 0f), -1f, metalLimbMat, jointBlueMat, whiteGloveMat);
            rightArmPivot = BuildArm("RightArmPivot", new Vector3(0.40f, 1.14f, 0f), 1f, metalLimbMat, jointBlueMat, whiteGloveMat);

            // 4. Mechanical Legs + Red, White & Blue Sneakers
            leftLegPivot = BuildLeg("LeftLegPivot", new Vector3(-0.17f, 0.55f, 0f), metalLimbMat, jointBlueMat, whiteGloveMat, sneakerRedMat, sneakerBlueMat);
            rightLegPivot = BuildLeg("RightLegPivot", new Vector3(0.17f, 0.55f, 0f), metalLimbMat, jointBlueMat, whiteGloveMat, sneakerRedMat, sneakerBlueMat);
        }

        private GameObject BuildEye(string eyeName, Vector3 localPos, Material sclera, Material iris, Material pupil)
        {
            GameObject eyeRoot = new GameObject(eyeName);
            eyeRoot.transform.SetParent(bodyTransform, false);
            eyeRoot.transform.localPosition = localPos;

            CreatePart("Sclera", eyeRoot.transform, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.19f, 0.23f, 0.03f), sclera);
            CreatePart("Iris", eyeRoot.transform, PrimitiveType.Sphere, new Vector3(0f, -0.01f, 0.012f), new Vector3(0.12f, 0.145f, 0.025f), iris);
            CreatePart("Pupil", eyeRoot.transform, PrimitiveType.Sphere, new Vector3(0f, -0.01f, 0.020f), new Vector3(0.07f, 0.085f, 0.02f), pupil);
            CreatePart("SparkleTop", eyeRoot.transform, PrimitiveType.Sphere, new Vector3(0.025f, 0.035f, 0.028f), new Vector3(0.035f, 0.035f, 0.015f), sclera);
            return eyeRoot;
        }

        private Transform BuildArm(string pivotName, Vector3 localPos, float sideSign, Material metal, Material jointBlue, Material whiteGlove)
        {
            GameObject pivot = new GameObject(pivotName);
            pivot.transform.SetParent(visualRoot, false);
            pivot.transform.localPosition = localPos;

            // Shoulder joint
            CreatePart("ShoulderJoint", pivot.transform, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.13f, 0.13f, 0.13f), jointBlue);
            // Upper mechanical arm
            CreatePart("UpperArm", pivot.transform, PrimitiveType.Cylinder, new Vector3(sideSign * 0.04f, -0.14f, 0f), new Vector3(0.075f, 0.14f, 0.075f), metal, Quaternion.Euler(0, 0, sideSign * 10f));
            // Elbow joint
            CreatePart("ElbowJoint", pivot.transform, PrimitiveType.Sphere, new Vector3(sideSign * 0.06f, -0.28f, 0f), new Vector3(0.105f, 0.105f, 0.105f), jointBlue);
            // Forearm
            CreatePart("Forearm", pivot.transform, PrimitiveType.Cylinder, new Vector3(sideSign * 0.07f, -0.40f, 0.02f), new Vector3(0.07f, 0.12f, 0.07f), metal);
            // White Cartoon Glove Cuff + Hand + Thumb
            CreatePart("GloveCuff", pivot.transform, PrimitiveType.Cylinder, new Vector3(sideSign * 0.07f, -0.50f, 0.03f), new Vector3(0.13f, 0.035f, 0.13f), whiteGlove);
            CreatePart("GlovePalm", pivot.transform, PrimitiveType.Sphere, new Vector3(sideSign * 0.07f, -0.58f, 0.04f), new Vector3(0.18f, 0.17f, 0.18f), whiteGlove);
            CreatePart("GloveThumb", pivot.transform, PrimitiveType.Sphere, new Vector3(-sideSign * 0.01f + sideSign * 0.07f, -0.56f, 0.11f), new Vector3(0.075f, 0.075f, 0.09f), whiteGlove);

            return pivot.transform;
        }

        private Transform BuildLeg(string pivotName, Vector3 localPos, Material metal, Material jointBlue, Material whiteMat, Material redMat, Material blueMat)
        {
            GameObject pivot = new GameObject(pivotName);
            pivot.transform.SetParent(visualRoot, false);
            pivot.transform.localPosition = localPos;

            // Hip joint
            CreatePart("HipJoint", pivot.transform, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.12f, 0.12f, 0.12f), jointBlue);
            // Mechanical Thigh & Shin
            CreatePart("LegShaft", pivot.transform, PrimitiveType.Cylinder, new Vector3(0f, -0.19f, 0f), new Vector3(0.085f, 0.18f, 0.085f), metal);
            CreatePart("KneeJoint", pivot.transform, PrimitiveType.Sphere, new Vector3(0f, -0.20f, 0.01f), new Vector3(0.11f, 0.11f, 0.11f), jointBlue);

            // Red, White, and Blue Sneaker!
            GameObject shoe = new GameObject("CartoonSneaker");
            shoe.transform.SetParent(pivot.transform, false);
            shoe.transform.localPosition = new Vector3(0f, -0.45f, 0.05f);

            // White rubber sole
            CreatePart("ShoeSoleWhite", shoe.transform, PrimitiveType.Cube, new Vector3(0f, -0.055f, 0.02f), new Vector3(0.20f, 0.06f, 0.34f), whiteMat);
            // Blue sneaker upper body
            CreatePart("ShoeUpperBlue", shoe.transform, PrimitiveType.Cube, new Vector3(0f, 0.015f, 0f), new Vector3(0.19f, 0.11f, 0.28f), blueMat);
            // White toe cap
            CreatePart("ShoeToeWhite", shoe.transform, PrimitiveType.Sphere, new Vector3(0f, -0.01f, 0.14f), new Vector3(0.185f, 0.11f, 0.15f), whiteMat);
            // Red racing stripe & tongue
            CreatePart("ShoeTongueRed", shoe.transform, PrimitiveType.Cube, new Vector3(0f, 0.075f, 0.03f), new Vector3(0.13f, 0.06f, 0.14f), redMat, Quaternion.Euler(-20f, 0f, 0f));
            CreatePart("ShoeHeelRed", shoe.transform, PrimitiveType.Cube, new Vector3(0f, 0.025f, -0.12f), new Vector3(0.195f, 0.09f, 0.07f), redMat);

            return pivot.transform;
        }

        private GameObject CreatePart(string partName, Transform parent, PrimitiveType type, Vector3 localPos, Vector3 localScale, Material mat, Quaternion? localRot = null)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = partName;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            if (localRot.HasValue) go.transform.localRotation = localRot.Value;

            // Remove primitive colliders on visual parts so CharacterController handles physics cleanly
            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }

            Renderer rend = go.GetComponent<Renderer>();
            if (rend != null && mat != null)
            {
                rend.sharedMaterial = mat;
            }
            return go;
        }

        private void CachePivots()
        {
            bodyTransform = visualRoot.Find("SmartphoneBody");
            leftArmPivot = visualRoot.Find("LeftArmPivot");
            rightArmPivot = visualRoot.Find("RightArmPivot");
            leftLegPivot = visualRoot.Find("LeftLegPivot");
            rightLegPivot = visualRoot.Find("RightLegPivot");
            if (bodyTransform != null)
            {
                leftEyeTransform = bodyTransform.Find("LeftEye");
                rightEyeTransform = bodyTransform.Find("RightEye");
                magicGemTransform = bodyTransform.Find("MagicGem");
            }
        }

        public void AnimateCharacter(float normalizedSpeed, bool isGrounded, bool isRunning)
        {
            if (visualRoot == null) return;

            float t = Time.time;

            // Friendly eye blink every ~3.5 seconds
            _blinkTimer += Time.deltaTime;
            if (!_isBlinking && _blinkTimer > 3.5f)
            {
                _isBlinking = true;
                _blinkTimer = 0f;
            }
            else if (_isBlinking && _blinkTimer > 0.12f)
            {
                _isBlinking = false;
                _blinkTimer = 0f;
            }

            float eyeScaleY = _isBlinking ? 0.12f : 1f;
            if (leftEyeTransform != null) leftEyeTransform.localScale = new Vector3(1f, eyeScaleY, 1f);
            if (rightEyeTransform != null) rightEyeTransform.localScale = new Vector3(1f, eyeScaleY, 1f);

            // Subtle floating pulse on top magical gem
            if (magicGemTransform != null)
            {
                float gemBob = Mathf.Sin(t * 3.2f) * 0.025f;
                magicGemTransform.localPosition = new Vector3(0f, 0.67f + gemBob, 0f);
            }

            if (!isGrounded)
            {
                // Heroic jump pose
                if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Lerp(leftArmPivot.localRotation, Quaternion.Euler(-115f, 0f, -15f), Time.deltaTime * 10f);
                if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Lerp(rightArmPivot.localRotation, Quaternion.Euler(-115f, 0f, 15f), Time.deltaTime * 10f);
                if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.Lerp(leftLegPivot.localRotation, Quaternion.Euler(25f, 0f, 0f), Time.deltaTime * 10f);
                if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Lerp(rightLegPivot.localRotation, Quaternion.Euler(-25f, 0f, 0f), Time.deltaTime * 10f);
                return;
            }

            if (normalizedSpeed > 0.05f)
            {
                float freq = isRunning ? 13f : 8.5f;
                float swing = isRunning ? 52f : 34f;
                float angle = Mathf.Sin(t * freq) * swing * Mathf.Clamp01(normalizedSpeed);

                if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.Euler(angle, 0f, 0f);
                if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Euler(-angle, 0f, 0f);
                if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(-angle * 0.85f, 0f, -6f);
                if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(angle * 0.85f, 0f, 6f);

                if (bodyTransform != null)
                {
                    float bounce = Mathf.Abs(Mathf.Sin(t * freq)) * (isRunning ? 0.06f : 0.03f);
                    bodyTransform.localPosition = new Vector3(0f, 1.08f + bounce, 0f);
                    bodyTransform.localRotation = Quaternion.Euler(isRunning ? 10f : 4f, 0f, Mathf.Sin(t * freq) * 2.5f);
                }
            }
            else
            {
                // Cheerful idle breathing
                float breath = Mathf.Sin(t * 2.4f) * 0.018f;
                if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.Lerp(leftLegPivot.localRotation, Quaternion.identity, Time.deltaTime * 8f);
                if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Lerp(rightLegPivot.localRotation, Quaternion.identity, Time.deltaTime * 8f);
                if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Lerp(leftArmPivot.localRotation, Quaternion.Euler(0f, 0f, -8f + Mathf.Sin(t * 2f) * 3f), Time.deltaTime * 8f);
                if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Lerp(rightArmPivot.localRotation, Quaternion.Euler(0f, 0f, 8f - Mathf.Sin(t * 2f) * 3f), Time.deltaTime * 8f);

                if (bodyTransform != null)
                {
                    bodyTransform.localPosition = new Vector3(0f, 1.08f + breath, 0f);
                    bodyTransform.localRotation = Quaternion.Lerp(bodyTransform.localRotation, Quaternion.identity, Time.deltaTime * 8f);
                }
            }
        }
    }
}
