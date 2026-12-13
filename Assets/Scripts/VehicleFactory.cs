using System;
using UnityEngine;

namespace JaduiMobileLife
{
    [Serializable]
    public struct VehicleCatalogEntry
    {
        public VehicleType type;
        public string name;
        public int price;
        public float topSpeed;
        public float acceleration;
        public float turnSpeed;
        public string description;
    }

    /// <summary>
    /// Procedural cartoon 3D vehicle builder for all 6 vehicle types:
    /// City Car, Sports Car, SUV, Motorcycle, Scooter, and Truck.
    /// </summary>
    public static class VehicleFactory
    {
        public static readonly VehicleCatalogEntry[] Catalog =
        {
            new VehicleCatalogEntry { type = VehicleType.CityCar, name = "Jadui City Car", price = 0, topSpeed = 24f, acceleration = 18f, turnSpeed = 95f, description = "Balanced compact cartoon sedan." },
            new VehicleCatalogEntry { type = VehicleType.Scooter, name = "Magic Scooter", price = 0, topSpeed = 20f, acceleration = 22f, turnSpeed = 125f, description = "Nimble street scooter for tight alleys." },
            new VehicleCatalogEntry { type = VehicleType.Motorcycle, name = "Turbo Moto", price = 350, topSpeed = 31f, acceleration = 26f, turnSpeed = 115f, description = "Fast two-wheeler with sharp lean!" },
            new VehicleCatalogEntry { type = VehicleType.SUV, name = "Explorer SUV", price = 500, topSpeed = 25f, acceleration = 19f, turnSpeed = 88f, description = "Tough family 4x4 with high durability." },
            new VehicleCatalogEntry { type = VehicleType.Truck, name = "Cargo Truck", price = 650, topSpeed = 21f, acceleration = 15f, turnSpeed = 76f, description = "Heavy hauler built for big deliveries." },
            new VehicleCatalogEntry { type = VehicleType.SportsCar, name = "Royal Hypercar", price = 1000, topSpeed = 38f, acceleration = 30f, turnSpeed = 108f, description = "Built for the Racing Area & Mansion VIPs." }
        };

        public static VehicleCatalogEntry GetInfo(VehicleType type)
        {
            foreach (VehicleCatalogEntry entry in Catalog)
            {
                if (entry.type == type) return entry;
            }
            return Catalog[0];
        }

        public static VehicleController SpawnVehicle(VehicleType type, Vector3 position, Quaternion rotation, Color paintColor, Transform parent = null)
        {
            VehicleCatalogEntry info = GetInfo(type);
            GameObject root = new GameObject("Vehicle_" + type);
            if (parent != null) root.transform.SetParent(parent, true);
            root.transform.position = position;
            root.transform.rotation = rotation;

            BoxCollider mainCol = root.AddComponent<BoxCollider>();
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 1100f;

            VehicleController vc = root.AddComponent<VehicleController>();
            vc.vehicleType = type;
            vc.displayName = info.name;
            vc.maxForwardSpeed = info.topSpeed;
            vc.acceleration = info.acceleration;
            vc.turnSpeed = info.turnSpeed;
            vc.isTwoWheeler = (type == VehicleType.Motorcycle || type == VehicleType.Scooter);
            vc.maxHealth = type == VehicleType.Truck || type == VehicleType.SUV ? 150f : 100f;
            vc.currentHealth = vc.maxHealth;

            GameObject visualBody = new GameObject("VisualBody");
            visualBody.transform.SetParent(root.transform, false);
            vc.visualBody = visualBody.transform;

            GameObject exitL = new GameObject("ExitLeft");
            exitL.transform.SetParent(root.transform, false);
            exitL.transform.localPosition = new Vector3(-2.1f, 0.2f, 0f);
            vc.exitPointLeft = exitL.transform;

            GameObject exitR = new GameObject("ExitRight");
            exitR.transform.SetParent(root.transform, false);
            exitR.transform.localPosition = new Vector3(2.1f, 0.2f, 0f);
            vc.exitPointRight = exitR.transform;

            Material paintMat = new Material(CartoonMaterialLibrary.GetSolid("VehPaint_" + type, paintColor, 0.72f, 0.22f));
            Material glassMat = CartoonMaterialLibrary.GetTransparent("VehGlass", new Color(0.28f, 0.68f, 0.96f, 0.65f));
            Material tireMat = CartoonMaterialLibrary.GetSolid("TireRubber", new Color(0.12f, 0.13f, 0.15f), 0.15f, 0.05f);
            Material rimMat = CartoonMaterialLibrary.GetSolid("WheelRim", new Color(0.86f, 0.90f, 0.94f), 0.8f, 0.65f);
            Material headlightMat = CartoonMaterialLibrary.GetEmissive("Headlight", Color.white, new Color(1f, 0.95f, 0.7f) * 1.1f);
            Material taillightMat = CartoonMaterialLibrary.GetEmissive("Taillight", Color.red, new Color(1f, 0.15f, 0.15f) * 1.1f);
            Material trimDarkMat = CartoonMaterialLibrary.GetSolid("VehTrimDark", new Color(0.18f, 0.20f, 0.25f), 0.35f, 0.2f);
            Material cargoWhiteMat = CartoonMaterialLibrary.GetSolid("CargoWhite", new Color(0.95f, 0.96f, 0.98f), 0.3f, 0.05f);

            switch (type)
            {
                case VehicleType.CityCar:
                    mainCol.center = new Vector3(0f, 0.75f, 0f);
                    mainCol.size = new Vector3(1.9f, 1.2f, 3.9f);
                    BuildFourWheels(root.transform, vc, 0.88f, 1.25f, 0.38f, tireMat, rimMat);
                    vc.paintableRenderers.Add(MakePart("BodyLower", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.62f, 0f), new Vector3(1.85f, 0.62f, 3.85f), paintMat));
                    vc.paintableRenderers.Add(MakePart("Cabin", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.14f, -0.15f), new Vector3(1.56f, 0.56f, 2.0f), paintMat));
                    MakePart("Windshield", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.12f, 0.85f), new Vector3(1.44f, 0.44f, 0.12f), glassMat, Quaternion.Euler(-22, 0, 0));
                    MakePart("RearWindow", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.12f, -1.14f), new Vector3(1.44f, 0.42f, 0.12f), glassMat, Quaternion.Euler(22, 0, 0));
                    AddLights(visualBody.transform, 0.66f, 0.64f, 1.94f, -1.94f, headlightMat, taillightMat);
                    break;

                case VehicleType.SportsCar:
                    mainCol.center = new Vector3(0f, 0.62f, 0f);
                    mainCol.size = new Vector3(2.05f, 1.0f, 4.3f);
                    BuildFourWheels(root.transform, vc, 0.96f, 1.40f, 0.38f, tireMat, rimMat);
                    vc.paintableRenderers.Add(MakePart("AeroBody", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.54f, 0f), new Vector3(2.0f, 0.48f, 4.25f), paintMat));
                    vc.paintableRenderers.Add(MakePart("LowCabin", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.92f, -0.15f), new Vector3(1.54f, 0.42f, 1.85f), paintMat));
                    MakePart("SportGlass", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.91f, 0.78f), new Vector3(1.44f, 0.34f, 0.14f), glassMat, Quaternion.Euler(-38, 0, 0));
                    MakePart("SpoilerWing", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.04f, -1.95f), new Vector3(1.92f, 0.08f, 0.36f), trimDarkMat);
                    MakePart("SpoilerStrutL", visualBody.transform, PrimitiveType.Cube, new Vector3(-0.6f, 0.88f, -1.92f), new Vector3(0.08f, 0.28f, 0.14f), trimDarkMat);
                    MakePart("SpoilerStrutR", visualBody.transform, PrimitiveType.Cube, new Vector3(0.6f, 0.88f, -1.92f), new Vector3(0.08f, 0.28f, 0.14f), trimDarkMat);
                    AddLights(visualBody.transform, 0.72f, 0.56f, 2.13f, -2.13f, headlightMat, taillightMat);
                    break;

                case VehicleType.SUV:
                    mainCol.center = new Vector3(0f, 0.92f, 0f);
                    mainCol.size = new Vector3(2.1f, 1.55f, 4.35f);
                    BuildFourWheels(root.transform, vc, 0.98f, 1.38f, 0.46f, tireMat, rimMat);
                    vc.paintableRenderers.Add(MakePart("SUVChassis", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.76f, 0f), new Vector3(2.05f, 0.72f, 4.3f), paintMat));
                    vc.paintableRenderers.Add(MakePart("SUVCabin", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.38f, -0.35f), new Vector3(1.92f, 0.68f, 2.8f), paintMat));
                    MakePart("RoofRack", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.75f, -0.35f), new Vector3(1.65f, 0.07f, 2.3f), trimDarkMat);
                    MakePart("SUVWindshield", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.35f, 1.06f), new Vector3(1.76f, 0.52f, 0.12f), glassMat, Quaternion.Euler(-16, 0, 0));
                    MakePart("SpareTire", visualBody.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.92f, -2.2f), new Vector3(0.75f, 0.15f, 0.75f), tireMat, Quaternion.Euler(90, 0, 0));
                    AddLights(visualBody.transform, 0.74f, 0.80f, 2.16f, -2.16f, headlightMat, taillightMat);
                    break;

                case VehicleType.Truck:
                    mainCol.center = new Vector3(0f, 1.1f, 0f);
                    mainCol.size = new Vector3(2.25f, 2.0f, 5.4f);
                    BuildFourWheels(root.transform, vc, 1.02f, 1.75f, 0.50f, tireMat, rimMat);
                    vc.paintableRenderers.Add(MakePart("TruckCab", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.15f, 1.65f), new Vector3(2.15f, 1.45f, 1.85f), paintMat));
                    MakePart("TruckGlass", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.42f, 2.58f), new Vector3(1.92f, 0.58f, 0.1f), glassMat);
                    MakePart("CargoBox", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 1.42f, -0.95f), new Vector3(2.22f, 1.82f, 3.2f), cargoWhiteMat);
                    MakePart("ChassisRail", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.48f, 0f), new Vector3(1.7f, 0.25f, 5.2f), trimDarkMat);
                    AddLights(visualBody.transform, 0.78f, 0.76f, 2.59f, -2.59f, headlightMat, taillightMat);
                    break;

                case VehicleType.Motorcycle:
                    mainCol.center = new Vector3(0f, 0.65f, 0f);
                    mainCol.size = new Vector3(0.85f, 1.1f, 2.25f);
                    BuildTwoWheels(root.transform, vc, 0.78f, 0.36f, tireMat, rimMat);
                    vc.paintableRenderers.Add(MakePart("MotoTank", visualBody.transform, PrimitiveType.Capsule, new Vector3(0f, 0.78f, 0.12f), new Vector3(0.45f, 0.52f, 0.45f), paintMat, Quaternion.Euler(78, 0, 0)));
                    MakePart("MotoSeat", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.72f, -0.32f), new Vector3(0.36f, 0.14f, 0.72f), trimDarkMat);
                    MakePart("Handlebar", visualBody.transform, PrimitiveType.Cylinder, new Vector3(0f, 1.05f, 0.52f), new Vector3(0.06f, 0.42f, 0.06f), rimMat, Quaternion.Euler(0, 0, 90));
                    MakePart("MotoHeadlight", visualBody.transform, PrimitiveType.Sphere, new Vector3(0f, 0.92f, 0.75f), new Vector3(0.22f, 0.22f, 0.22f), headlightMat);
                    break;

                case VehicleType.Scooter:
                    mainCol.center = new Vector3(0f, 0.62f, 0f);
                    mainCol.size = new Vector3(0.8f, 1.05f, 1.9f);
                    BuildTwoWheels(root.transform, vc, 0.64f, 0.27f, tireMat, rimMat);
                    vc.paintableRenderers.Add(MakePart("ScooterDeck", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.36f, 0f), new Vector3(0.42f, 0.14f, 1.15f), paintMat));
                    vc.paintableRenderers.Add(MakePart("ScooterFrontShield", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.72f, 0.52f), new Vector3(0.38f, 0.68f, 0.22f), paintMat, Quaternion.Euler(-12, 0, 0)));
                    MakePart("ScooterSeat", visualBody.transform, PrimitiveType.Cube, new Vector3(0f, 0.68f, -0.35f), new Vector3(0.34f, 0.14f, 0.58f), trimDarkMat);
                    MakePart("ScooterHandle", visualBody.transform, PrimitiveType.Cylinder, new Vector3(0f, 1.08f, 0.46f), new Vector3(0.05f, 0.36f, 0.05f), rimMat, Quaternion.Euler(0, 0, 90));
                    MakePart("ScooterLamp", visualBody.transform, PrimitiveType.Sphere, new Vector3(0f, 0.92f, 0.65f), new Vector3(0.18f, 0.18f, 0.16f), headlightMat);
                    break;
            }

            return vc;
        }

        private static void BuildFourWheels(Transform root, VehicleController vc, float halfWidth, float wheelBaseZ, float radius, Material tireMat, Material rimMat)
        {
            vc.frontWheels.Add(CreateWheel("WheelFL", root, new Vector3(-halfWidth, radius, wheelBaseZ), radius, tireMat, rimMat));
            vc.frontWheels.Add(CreateWheel("WheelFR", root, new Vector3(halfWidth, radius, wheelBaseZ), radius, tireMat, rimMat));
            vc.rearWheels.Add(CreateWheel("WheelRL", root, new Vector3(-halfWidth, radius, -wheelBaseZ), radius, tireMat, rimMat));
            vc.rearWheels.Add(CreateWheel("WheelRR", root, new Vector3(halfWidth, radius, -wheelBaseZ), radius, tireMat, rimMat));
        }

        private static void BuildTwoWheels(Transform root, VehicleController vc, float wheelBaseZ, float radius, Material tireMat, Material rimMat)
        {
            vc.frontWheels.Add(CreateWheel("WheelFront", root, new Vector3(0f, radius, wheelBaseZ), radius, tireMat, rimMat));
            vc.rearWheels.Add(CreateWheel("WheelRear", root, new Vector3(0f, radius, -wheelBaseZ), radius, tireMat, rimMat));
        }

        private static Transform CreateWheel(string name, Transform parent, Vector3 localPos, float radius, Material tireMat, Material rimMat)
        {
            GameObject pivot = new GameObject(name);
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = localPos;

            MakePart("Tire", pivot.transform, PrimitiveType.Cylinder, Vector3.zero, new Vector3(radius * 2f, 0.16f, radius * 2f), tireMat, Quaternion.Euler(0, 0, 90));
            MakePart("Rim", pivot.transform, PrimitiveType.Cylinder, Vector3.zero, new Vector3(radius * 1.15f, 0.18f, radius * 1.15f), rimMat, Quaternion.Euler(0, 0, 90));
            return pivot.transform;
        }

        private static void AddLights(Transform parent, float xOffset, float yOffset, float frontZ, float rearZ, Material head, Material tail)
        {
            MakePart("HeadlightL", parent, PrimitiveType.Cube, new Vector3(-xOffset, yOffset, frontZ), new Vector3(0.28f, 0.14f, 0.06f), head);
            MakePart("HeadlightR", parent, PrimitiveType.Cube, new Vector3(xOffset, yOffset, frontZ), new Vector3(0.28f, 0.14f, 0.06f), head);
            MakePart("TaillightL", parent, PrimitiveType.Cube, new Vector3(-xOffset, yOffset, rearZ), new Vector3(0.30f, 0.14f, 0.06f), tail);
            MakePart("TaillightR", parent, PrimitiveType.Cube, new Vector3(xOffset, yOffset, rearZ), new Vector3(0.30f, 0.14f, 0.06f), tail);
        }

        private static Renderer MakePart(string name, Transform parent, PrimitiveType primitive, Vector3 localPos, Vector3 localScale, Material mat, Quaternion? localRot = null)
        {
            GameObject go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            if (localRot.HasValue) go.transform.localRotation = localRot.Value;

            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(col);
                else UnityEngine.Object.DestroyImmediate(col);
            }

            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return r;
        }
    }
}
