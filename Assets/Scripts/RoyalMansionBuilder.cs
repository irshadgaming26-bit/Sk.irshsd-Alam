using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Builds the special Royal Mansion estate on the eastern peninsula:
    /// - Perimeter walls & grand golden gate
    /// - Driveway, fountain plaza & VIP parking area
    /// - Grand exterior with columns, balconies & domes
    /// - Enterable interior (Grand Foyer, staircase, Royal Lounge, Banquet Hall, Trophy Room)
    /// - Mansion Garage, Royal Garden with gazebo, and Swimming Pool deck
    /// </summary>
    public static class RoyalMansionBuilder
    {
        public static Transform BuildRoyalMansion(Transform parent, Vector3 origin)
        {
            GameObject estate = new GameObject("RoyalMansionEstate");
            estate.transform.SetParent(parent, false);
            estate.transform.position = origin;
            estate.tag = "RoyalMansion";

            Material marbleMat = CartoonMaterialLibrary.GetSolid("MansionMarble", new Color(0.97f, 0.95f, 0.90f), 0.55f, 0.05f);
            Material creamWallMat = CartoonMaterialLibrary.GetSolid("MansionCream", new Color(0.95f, 0.90f, 0.80f), 0.25f, 0.02f);
            Material goldMat = CartoonMaterialLibrary.GetSolid("RoyalGold", new Color(0.96f, 0.76f, 0.16f), 0.82f, 0.65f);
            Material royalBlueRoof = CartoonMaterialLibrary.GetSolid("RoyalRoofBlue", new Color(0.14f, 0.36f, 0.82f), 0.45f, 0.1f);
            Material redCarpetMat = CartoonMaterialLibrary.GetSolid("RoyalCarpet", new Color(0.84f, 0.14f, 0.18f), 0.1f, 0f);
            Material poolWaterMat = CartoonMaterialLibrary.GetTransparent("PoolWater", new Color(0.10f, 0.78f, 0.95f, 0.78f));
            Material hedgeMat = CartoonMaterialLibrary.GetSolid("GardenHedge", new Color(0.18f, 0.58f, 0.24f), 0.1f, 0f);
            Material pavementMat = CartoonMaterialLibrary.GetSolid("EstatePavement", new Color(0.86f, 0.83f, 0.78f), 0.2f, 0f);
            Material darkWoodMat = CartoonMaterialLibrary.GetSolid("MansionWood", new Color(0.45f, 0.26f, 0.14f), 0.35f, 0.05f);
            Material warmLightMat = CartoonMaterialLibrary.GetEmissive("ChandelierGlow", Color.white, new Color(1f, 0.9f, 0.55f) * 1.1f);

            // Estate Ground Courtyard Slab
            MakeBox("EstatePlaza", estate.transform, new Vector3(0f, 0.04f, 0f), new Vector3(76f, 0.08f, 92f), pavementMat);

            // Perimeter Walls & Grand Entrance Gate (facing West toward bridge at local X = -38)
            MakeBox("WallNorth", estate.transform, new Vector3(0f, 2f, 46f), new Vector3(76f, 4f, 1.2f), creamWallMat);
            MakeBox("WallSouth", estate.transform, new Vector3(0f, 2f, -46f), new Vector3(76f, 4f, 1.2f), creamWallMat);
            MakeBox("WallEast", estate.transform, new Vector3(38f, 2f, 0f), new Vector3(1.2f, 4f, 92f), creamWallMat);
            MakeBox("WallWestNorth", estate.transform, new Vector3(-38f, 2f, 26f), new Vector3(1.2f, 4f, 40f), creamWallMat);
            MakeBox("WallWestSouth", estate.transform, new Vector3(-38f, 2f, -26f), new Vector3(1.2f, 4f, 40f), creamWallMat);

            // Grand Golden Gate Pillars + Archway
            MakeBox("GatePillarL", estate.transform, new Vector3(-38f, 3.2f, 6.2f), new Vector3(2.2f, 6.4f, 2.2f), marbleMat);
            MakeBox("GatePillarR", estate.transform, new Vector3(-38f, 3.2f, -6.2f), new Vector3(2.2f, 6.4f, 2.2f), marbleMat);
            MakeBox("GateArch", estate.transform, new Vector3(-38f, 6.2f, 0f), new Vector3(1.8f, 1.2f, 14.5f), goldMat);

            // Red Carpet Driveway & Fountain Plaza
            MakeBox("DrivewayCarpet", estate.transform, new Vector3(-22f, 0.09f, 0f), new Vector3(32f, 0.04f, 8f), redCarpetMat);
            MakeCylinder("FountainBasin", estate.transform, new Vector3(-22f, 0.45f, 0f), new Vector3(8f, 0.45f, 8f), marbleMat);
            MakeCylinder("FountainWater", estate.transform, new Vector3(-22f, 0.78f, 0f), new Vector3(6.8f, 0.16f, 6.8f), poolWaterMat);
            MakeCylinder("FountainSpire", estate.transform, new Vector3(-22f, 1.8f, 0f), new Vector3(1.2f, 1.3f, 1.2f), goldMat);

            // Main Mansion Building (centered around local X = +8, Z = 0, footprint 26m x 32m, enterable!)
            GameObject mansion = new GameObject("MansionBuilding");
            mansion.transform.SetParent(estate.transform, false);
            mansion.transform.localPosition = new Vector3(8f, 0f, 0f);

            // Marble Floor
            MakeBox("MansionFloor", mansion.transform, new Vector3(0f, 0.15f, 0f), new Vector3(26f, 0.3f, 32f), marbleMat);
            MakeBox("EntrySteps", mansion.transform, new Vector3(-14.2f, 0.1f, 0f), new Vector3(2.6f, 0.2f, 9f), marbleMat);

            // Exterior Walls with wide open Front Entrance (-X side, Z = -3.5..+3.5)
            MakeBox("FrontWallLeft", mansion.transform, new Vector3(-12.5f, 4.5f, 9.75f), new Vector3(1f, 9f, 12.5f), creamWallMat);
            MakeBox("FrontWallRight", mansion.transform, new Vector3(-12.5f, 4.5f, -9.75f), new Vector3(1f, 9f, 12.5f), creamWallMat);
            MakeBox("FrontWallOverDoor", mansion.transform, new Vector3(-12.5f, 7.2f, 0f), new Vector3(1f, 3.6f, 7f), creamWallMat);

            // Grand Entrance Columns & Portico Balcony
            MakeCylinder("PorticoCol1", mansion.transform, new Vector3(-15.5f, 3.8f, 4.2f), new Vector3(0.9f, 3.8f, 0.9f), marbleMat);
            MakeCylinder("PorticoCol2", mansion.transform, new Vector3(-15.5f, 3.8f, -4.2f), new Vector3(0.9f, 3.8f, 0.9f), marbleMat);
            MakeBox("PorticoRoof", mansion.transform, new Vector3(-14.5f, 7.8f, 0f), new Vector3(4.5f, 0.6f, 11.5f), goldMat);

            // Back, North, South Exterior Walls
            MakeBox("BackWall", mansion.transform, new Vector3(12.5f, 4.5f, 0f), new Vector3(1f, 9f, 32f), creamWallMat);
            MakeBox("NorthWall", mansion.transform, new Vector3(0f, 4.5f, 15.5f), new Vector3(26f, 9f, 1f), creamWallMat);
            // Leave South doorway into Mansion Garage side
            MakeBox("SouthWallWest", mansion.transform, new Vector3(-6.5f, 4.5f, -15.5f), new Vector3(13f, 9f, 1f), creamWallMat);
            MakeBox("SouthWallEast", mansion.transform, new Vector3(8.5f, 4.5f, -15.5f), new Vector3(9f, 9f, 1f), creamWallMat);
            MakeBox("SouthWallOverDoor", mansion.transform, new Vector3(2f, 7.2f, -15.5f), new Vector3(4f, 3.6f, 1f), creamWallMat);

            // Roof & Royal Domes
            MakeBox("MansionRoof", mansion.transform, new Vector3(0f, 9.3f, 0f), new Vector3(27.5f, 0.8f, 33.5f), royalBlueRoof);
            MakeSphere("CenterDome", mansion.transform, new Vector3(0f, 11.5f, 0f), new Vector3(10f, 5.5f, 10f), royalBlueRoof);
            MakeSphere("DomeFinial", mansion.transform, new Vector3(0f, 14.7f, 0f), new Vector3(1.2f, 1.5f, 1.2f), goldMat);
            MakeSphere("SideDomeN", mansion.transform, new Vector3(0f, 10.6f, 10.5f), new Vector3(5.5f, 3.5f, 5.5f), goldMat);
            MakeSphere("SideDomeS", mansion.transform, new Vector3(0f, 10.6f, -10.5f), new Vector3(5.5f, 3.5f, 5.5f), goldMat);

            // Interior Rooms & Furniture (Enterable!)
            // 1. Grand Foyer Carpet + Chandelier + Mezzanine Staircase
            MakeBox("FoyerCarpet", mansion.transform, new Vector3(-3f, 0.32f, 0f), new Vector3(16f, 0.05f, 5f), redCarpetMat);
            MakeSphere("GrandChandelier", mansion.transform, new Vector3(0f, 7.6f, 0f), new Vector3(2.8f, 1.1f, 2.8f), warmLightMat);

            // Interior divider walls with wide doorways
            MakeBox("DividerLounge", mansion.transform, new Vector3(2f, 4.5f, 9.5f), new Vector3(1f, 9f, 11f), creamWallMat);
            MakeBox("DividerBanquet", mansion.transform, new Vector3(2f, 4.5f, -9.5f), new Vector3(1f, 9f, 11f), creamWallMat);

            // Walkable Staircase to Upper Balcony Platform
            for (int s = 0; s < 8; s++)
            {
                MakeBox("Stair_" + s, mansion.transform, new Vector3(7.5f + s * 0.55f, 0.5f + s * 0.5f, 0f), new Vector3(0.65f, 0.45f, 3.4f), marbleMat);
            }
            MakeBox("UpperGalleryFloor", mansion.transform, new Vector3(9.5f, 4.5f, 0f), new Vector3(5f, 0.4f, 28f), marbleMat);

            // Royal Lounge Room (North Interior)
            MakeBox("LoungeRug", mansion.transform, new Vector3(-5f, 0.33f, 10.5f), new Vector3(7f, 0.04f, 6f), royalBlueRoof);
            MakeBox("RoyalSofa1", mansion.transform, new Vector3(-5f, 0.75f, 13.2f), new Vector3(4.5f, 0.8f, 1.3f), redCarpetMat);
            MakeBox("CoffeeTable", mansion.transform, new Vector3(-5f, 0.6f, 10.5f), new Vector3(2.4f, 0.45f, 1.4f), goldMat);

            // Royal Banquet Room (South Interior)
            MakeBox("BanquetTable", mansion.transform, new Vector3(-5f, 0.9f, -10.5f), new Vector3(6.2f, 0.25f, 2.2f), darkWoodMat);
            MakeBox("BanquetTableLeg1", mansion.transform, new Vector3(-7.2f, 0.5f, -10.5f), new Vector3(0.4f, 0.8f, 1.4f), goldMat);
            MakeBox("BanquetTableLeg2", mansion.transform, new Vector3(-2.8f, 0.5f, -10.5f), new Vector3(0.4f, 0.8f, 1.4f), goldMat);

            // Trophy / Throne Pedestal (East Interior)
            MakeBox("ThronePedestal", mansion.transform, new Vector3(9.5f, 0.55f, 9f), new Vector3(3.2f, 0.5f, 3.2f), goldMat);
            MakeBox("RoyalThrone", mansion.transform, new Vector3(10.2f, 1.5f, 9f), new Vector3(1.4f, 1.8f, 1.6f), redCarpetMat);

            // Mansion Garage (South Wing, local Z = -28)
            GameObject garage = new GameObject("MansionGarage");
            garage.transform.SetParent(estate.transform, false);
            garage.transform.localPosition = new Vector3(8f, 0f, -29f);
            MakeBox("GarageFloor", garage.transform, new Vector3(0f, 0.1f, 0f), new Vector3(16f, 0.2f, 14f), pavementMat);
            MakeBox("GarageRoof", garage.transform, new Vector3(0f, 4.6f, 0f), new Vector3(16.5f, 0.5f, 14.5f), royalBlueRoof);
            MakeBox("GarageBack", garage.transform, new Vector3(7.8f, 2.3f, 0f), new Vector3(0.6f, 4.6f, 14f), creamWallMat);
            MakeBox("GarageSideS", garage.transform, new Vector3(0f, 2.3f, -6.8f), new Vector3(16f, 4.6f, 0.6f), creamWallMat);
            MakeBox("GaragePillarN", garage.transform, new Vector3(-7.5f, 2.3f, 6.5f), new Vector3(0.9f, 4.6f, 0.9f), marbleMat);
            MakeBox("GaragePillarS", garage.transform, new Vector3(-7.5f, 2.3f, -6.5f), new Vector3(0.9f, 4.6f, 0.9f), marbleMat);

            // VIP Parking Area (West of Mansion Garage)
            for (int p = 0; p < 3; p++)
            {
                MakeBox("VipBay_" + p, estate.transform, new Vector3(-14f, 0.09f, -24f - p * 5.2f), new Vector3(7.5f, 0.03f, 3.8f), goldMat);
            }

            // Royal Garden & Gazebo (North Wing, local Z = +31)
            GameObject garden = new GameObject("RoyalGarden");
            garden.transform.SetParent(estate.transform, false);
            garden.transform.localPosition = new Vector3(0f, 0f, 31f);
            MakeBox("GardenLawn", garden.transform, new Vector3(0f, 0.09f, 0f), new Vector3(36f, 0.06f, 22f), CartoonMaterialLibrary.GetGrassMaterial());
            MakeBox("Hedge1", garden.transform, new Vector3(-12f, 0.7f, 6f), new Vector3(8f, 1.3f, 1.5f), hedgeMat);
            MakeBox("Hedge2", garden.transform, new Vector3(-12f, 0.7f, -6f), new Vector3(8f, 1.3f, 1.5f), hedgeMat);
            MakeCylinder("GazeboBase", garden.transform, new Vector3(2f, 0.25f, 0f), new Vector3(7f, 0.25f, 7f), marbleMat);
            MakeSphere("GazeboDome", garden.transform, new Vector3(2f, 4.4f, 0f), new Vector3(7.2f, 2.6f, 7.2f), goldMat);
            for (int c = 0; c < 4; c++)
            {
                float ang = c * 90f * Mathf.Deg2Rad;
                MakeCylinder("GazeboCol_" + c, garden.transform, new Vector3(2f + Mathf.Cos(ang) * 2.8f, 2.2f, Mathf.Sin(ang) * 2.8f), new Vector3(0.45f, 2f, 0.45f), marbleMat);
            }

            // Swimming Pool Area (North-East of Mansion)
            GameObject pool = new GameObject("SwimmingPoolArea");
            pool.transform.SetParent(estate.transform, false);
            pool.transform.localPosition = new Vector3(26f, 0f, 24f);
            MakeBox("PoolDeck", pool.transform, new Vector3(0f, 0.1f, 0f), new Vector3(18f, 0.2f, 24f), marbleMat);
            MakeBox("PoolWater", pool.transform, new Vector3(0f, 0.22f, 0f), new Vector3(11f, 0.18f, 17f), poolWaterMat);
            MakeBox("DivingBoard", pool.transform, new Vector3(0f, 0.65f, 9.2f), new Vector3(1.2f, 0.14f, 3.2f), goldMat);
            // Pool Loungers
            MakeBox("Lounger1", pool.transform, new Vector3(-7f, 0.35f, -3f), new Vector3(1.4f, 0.35f, 3.2f), redCarpetMat);
            MakeBox("Lounger2", pool.transform, new Vector3(-7f, 0.35f, 3f), new Vector3(1.4f, 0.35f, 3.2f), redCarpetMat);

            return estate.transform;
        }

        private static void MakeBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void MakeCylinder(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void MakeSphere(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }
}
