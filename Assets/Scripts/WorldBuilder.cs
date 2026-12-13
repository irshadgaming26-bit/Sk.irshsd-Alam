using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Constructs the full 3D Cartoon Open World for JADUI MOBILE LIFE:
    /// Modern City, Small Village, Wide Roads, Houses & Apartments, Shops & Markets,
    /// Petrol Station, Police Station, Hospital, School, Parks & Playgrounds,
    /// Garage Hub, Racing Area, River & Bridges, and the Royal Mansion Estate.
    /// </summary>
    public class WorldBuilder : MonoBehaviour
    {
        public Transform worldRoot;
        public Transform garageVehicleSpawnPoint;

        public void BuildWorldIfNeeded()
        {
            if (worldRoot != null) return;

            GameObject existing = GameObject.Find("JaduiOpenWorldRoot");
            if (existing != null)
            {
                worldRoot = existing.transform;
                Transform sp = existing.transform.Find("GarageSpawnPoint");
                if (sp != null) garageVehicleSpawnPoint = sp;
                return;
            }

            GameObject rootObj = new GameObject("JaduiOpenWorldRoot");
            worldRoot = rootObj.transform;

            BuildLightingAndSky();
            BuildTerrainAndRiver();
            BuildRoadNetwork();
            BuildBridges();
            BuildModernCity();
            BuildSmallVillage();
            BuildRacingArea();
            BuildParksAndPlaygrounds();
            RoyalMansionBuilder.BuildRoyalMansion(worldRoot, new Vector3(115f, 0f, 0f));
            SpawnInitialWorldVehicles();
            SpawnCollectibleCoins();
        }

        private void BuildLightingAndSky()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.72f, 0.78f, 0.88f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.65f, 0.85f, 0.98f);
            RenderSettings.fogStartDistance = 135f;
            RenderSettings.fogEndDistance = 290f;

            if (Camera.main != null)
            {
                Camera.main.backgroundColor = new Color(0.45f, 0.78f, 0.98f);
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
                Camera.main.farClipPlane = 320f;
            }

            if (FindObjectOfType<Light>() == null)
            {
                GameObject sunGo = new GameObject("CartoonSunLight");
                sunGo.transform.SetParent(worldRoot, false);
                sunGo.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
                Light sun = sunGo.AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.color = new Color(1f, 0.96f, 0.88f);
                sun.intensity = 1.15f;
                sun.shadows = LightShadows.Soft;
            }
        }

        private void BuildTerrainAndRiver()
        {
            Material grassMat = CartoonMaterialLibrary.GetGrassMaterial();
            Material waterMat = CartoonMaterialLibrary.GetTransparent("RiverWater", new Color(0.12f, 0.65f, 0.92f, 0.82f));
            Material sandMat = CartoonMaterialLibrary.GetSolid("RiverBank", new Color(0.88f, 0.80f, 0.56f), 0.1f, 0f);

            // West Mainland Ground (X: -180 to +48)
            GameObject westGround = CreateBox("GroundMainland", worldRoot, new Vector3(-66f, -0.5f, 0f), new Vector3(228f, 1f, 360f), grassMat);
            westGround.layer = LayerMask.NameToLayer("Default");

            // East Royal Mansion Peninsula Ground (X: +68 to +180)
            CreateBox("GroundPeninsula", worldRoot, new Vector3(124f, -0.5f, 0f), new Vector3(112f, 1f, 360f), grassMat);

            // Riverbed & Water Channel (X: +48 to +68)
            CreateBox("RiverBed", worldRoot, new Vector3(58f, -2.5f, 0f), new Vector3(22f, 1f, 360f), sandMat);
            GameObject riverWater = CreateBox("RiverWater", worldRoot, new Vector3(58f, -0.55f, 0f), new Vector3(20f, 0.3f, 360f), waterMat);
            riverWater.tag = "Water";

            // Invisible Perimeter World Borders so player doesn't fall off map edge
            CreateInvisibleWall("BorderNorth", new Vector3(0f, 5f, 178f), new Vector3(360f, 12f, 2f));
            CreateInvisibleWall("BorderSouth", new Vector3(0f, 5f, -178f), new Vector3(360f, 12f, 2f));
            CreateInvisibleWall("BorderWest", new Vector3(-178f, 5f, 0f), new Vector3(2f, 12f, 360f));
            CreateInvisibleWall("BorderEast", new Vector3(178f, 5f, 0f), new Vector3(2f, 12f, 360f));
        }

        private void BuildRoadNetwork()
        {
            Material roadMat = CartoonMaterialLibrary.GetRoadMaterial();
            Material sidewalkMat = CartoonMaterialLibrary.GetSolid("Sidewalk", new Color(0.82f, 0.83f, 0.86f), 0.15f, 0f);

            // Central East-West Boulevard (Z = 0, split across river by bridge)
            CreateRoad("Road_MainEW_West", new Vector3(-52f, 0.03f, 0f), new Vector3(200f, 0.06f, 12f), roadMat, true);
            CreateRoad("Road_MainEW_East", new Vector3(74f, 0.03f, 0f), new Vector3(16f, 0.06f, 12f), roadMat, true);

            // Central North-South City Avenue (X = 0)
            CreateRoad("Road_CenterNS", new Vector3(0f, 0.035f, 0f), new Vector3(12f, 0.06f, 240f), roadMat, false);

            // West Ring Road (X = -62)
            CreateRoad("Road_WestRing", new Vector3(-62f, 0.032f, 0f), new Vector3(11f, 0.06f, 240f), roadMat, false);

            // South Village Avenue (Z = -70)
            CreateRoad("Road_SouthVillage", new Vector3(-48f, 0.034f, -70f), new Vector3(195f, 0.06f, 11f), roadMat, true);

            // North Race & School Boulevard (Z = +72)
            CreateRoad("Road_NorthBlvd", new Vector3(-48f, 0.034f, 72f), new Vector3(195f, 0.06f, 11f), roadMat, true);

            // City Sidewalk Plaza strips
            CreateBox("CitySidewalkCenter", worldRoot, new Vector3(0f, 0.015f, 0f), new Vector3(95f, 0.03f, 95f), sidewalkMat);
        }

        private void BuildBridges()
        {
            Material bridgeDeckMat = CartoonMaterialLibrary.GetSolid("BridgeDeck", new Color(0.55f, 0.58f, 0.64f), 0.25f, 0.1f);
            Material railMat = CartoonMaterialLibrary.GetSolid("BridgeRail", new Color(0.95f, 0.72f, 0.18f), 0.4f, 0.2f);
            Material archMat = CartoonMaterialLibrary.GetSolid("BridgeArch", new Color(0.20f, 0.52f, 0.92f), 0.4f, 0.2f);

            CreateBridge("MainRoyalBridge", new Vector3(58f, 0.18f, 0f), bridgeDeckMat, railMat, archMat);
            CreateBridge("SouthScenicBridge", new Vector3(58f, 0.18f, -70f), bridgeDeckMat, railMat, archMat);
        }

        private void CreateBridge(string bridgeName, Vector3 center, Material deck, Material rail, Material arch)
        {
            GameObject b = new GameObject(bridgeName);
            b.transform.SetParent(worldRoot, false);
            b.transform.position = center;

            // Main bridge deck spanning X = -12 to +12 (width 24m)
            CreateBox("BridgeDeck", b.transform, Vector3.zero, new Vector3(24f, 0.5f, 12f), deck);
            // Smooth entry ramps
            GameObject rampW = CreateBox("RampWest", b.transform, new Vector3(-13.5f, -0.1f, 0f), new Vector3(4f, 0.35f, 12f), deck);
            rampW.transform.localRotation = Quaternion.Euler(0, 0, 5f);
            GameObject rampE = CreateBox("RampEast", b.transform, new Vector3(13.5f, -0.1f, 0f), new Vector3(4f, 0.35f, 12f), deck);
            rampE.transform.localRotation = Quaternion.Euler(0, 0, -5f);

            // Guardrails & Decorative Arches
            CreateBox("RailNorth", b.transform, new Vector3(0f, 0.7f, 5.7f), new Vector3(24f, 0.9f, 0.45f), rail);
            CreateBox("RailSouth", b.transform, new Vector3(0f, 0.7f, -5.7f), new Vector3(24f, 0.9f, 0.45f), rail);
            CreateBox("ArchTopN", b.transform, new Vector3(0f, 3.8f, 5.7f), new Vector3(14f, 0.7f, 0.6f), arch);
            CreateBox("ArchTopS", b.transform, new Vector3(0f, 3.8f, -5.7f), new Vector3(14f, 0.7f, 0.6f), arch);
        }

        private void BuildModernCity()
        {
            Material wallBlue = CartoonMaterialLibrary.GetSolid("CityBlue", new Color(0.32f, 0.65f, 0.95f));
            Material wallOrange = CartoonMaterialLibrary.GetSolid("CityOrange", new Color(0.98f, 0.62f, 0.25f));
            Material wallMint = CartoonMaterialLibrary.GetSolid("CityMint", new Color(0.36f, 0.84f, 0.66f));
            Material wallYellow = CartoonMaterialLibrary.GetSolid("CityYellow", new Color(0.98f, 0.84f, 0.32f));
            Material wallWhite = CartoonMaterialLibrary.GetSolid("CityWhite", new Color(0.96f, 0.97f, 0.98f));
            Material redMat = CartoonMaterialLibrary.GetSolid("CityRed", new Color(0.92f, 0.24f, 0.24f));
            Material darkRoof = CartoonMaterialLibrary.GetSolid("CityDarkRoof", new Color(0.24f, 0.27f, 0.34f));
            Material policeBlue = CartoonMaterialLibrary.GetSolid("PoliceBlue", new Color(0.12f, 0.35f, 0.85f));
            Material glassGlow = CartoonMaterialLibrary.GetEmissive("WindowGlow", new Color(0.65f, 0.90f, 1f), new Color(0.18f, 0.42f, 0.55f));

            // 1. Apartments & Skyscrapers
            CreateCartoonBuilding("Apartment_A", new Vector3(-42f, 0f, 22f), new Vector3(14f, 16f, 14f), wallOrange, darkRoof, glassGlow);
            CreateCartoonBuilding("Apartment_B", new Vector3(-42f, 0f, -24f), new Vector3(14f, 14f, 14f), wallMint, darkRoof, glassGlow);
            CreateCartoonBuilding("CityTower_C", new Vector3(34f, 0f, -38f), new Vector3(13f, 22f, 13f), wallBlue, darkRoof, glassGlow);
            CreateCartoonBuilding("House_Modern1", new Vector3(-20f, 0f, 44f), new Vector3(10f, 6.5f, 10f), wallYellow, redMat, glassGlow);

            // 2. Shops & Markets (X: -20, Z: +18) with interactive Shop Stall!
            GameObject market = CreateCartoonBuilding("CityMarketHall", new Vector3(-20f, 0f, 18f), new Vector3(14f, 7f, 10f), wallOrange, redMat, glassGlow);
            CreateBox("MarketAwning", market.transform, new Vector3(0f, 3.2f, -5.8f), new Vector3(12f, 0.35f, 2.5f), wallYellow);
            GameObject shopTrigger = new GameObject("CityShopStall");
            shopTrigger.transform.SetParent(worldRoot, false);
            shopTrigger.transform.position = new Vector3(-20f, 1f, 11.5f);
            BoxCollider shopCol = shopTrigger.AddComponent<BoxCollider>();
            shopCol.isTrigger = true;
            shopCol.size = new Vector3(4f, 3f, 3f);
            ShopInteractable shopComp = shopTrigger.AddComponent<ShopInteractable>();
            shopComp.shopName = "Jadui Super Market";
            CreateBeaconRing(shopTrigger.transform, new Color(0.98f, 0.78f, 0.14f));

            // 3. Petrol Station (X: +22, Z: -18)
            GameObject petrol = new GameObject("PetrolStation");
            petrol.transform.SetParent(worldRoot, false);
            petrol.transform.position = new Vector3(22f, 0f, -18f);
            CreateBox("PetrolPad", petrol.transform, new Vector3(0f, 0.05f, 0f), new Vector3(14f, 0.1f, 12f), darkRoof);
            CreateBox("PetrolCanopy", petrol.transform, new Vector3(0f, 4.6f, 0f), new Vector3(12f, 0.6f, 9f), redMat);
            CreateBox("CanopyPillarL", petrol.transform, new Vector3(-4.8f, 2.3f, 0f), new Vector3(0.7f, 4.6f, 0.7f), wallWhite);
            CreateBox("CanopyPillarR", petrol.transform, new Vector3(4.8f, 2.3f, 0f), new Vector3(0.7f, 4.6f, 0.7f), wallWhite);
            CreateBox("FuelPump1", petrol.transform, new Vector3(-2f, 1.1f, 0f), new Vector3(1.1f, 2.1f, 0.9f), wallYellow);
            CreateBox("FuelPump2", petrol.transform, new Vector3(2f, 1.1f, 0f), new Vector3(1.1f, 2.1f, 0.9f), wallYellow);
            BoxCollider refuelCol = petrol.AddComponent<BoxCollider>();
            refuelCol.isTrigger = true;
            refuelCol.center = new Vector3(0f, 1.5f, 0f);
            refuelCol.size = new Vector3(12f, 3f, 9f);
            ShopInteractable petrolShop = petrol.AddComponent<ShopInteractable>();
            petrolShop.shopName = "Turbo Petrol & Repair";
            petrolShop.isPetrolStation = true;

            // 4. Police Station (X: +22, Z: +20)
            GameObject police = CreateCartoonBuilding("PoliceStation", new Vector3(22f, 0f, 20f), new Vector3(14f, 8.5f, 12f), wallWhite, policeBlue, glassGlow);
            CreateBox("PoliceStripe", police.transform, new Vector3(0f, 4.5f, 0f), new Vector3(14.3f, 1.2f, 12.3f), policeBlue);
            CreateBox("PoliceSiren", police.transform, new Vector3(0f, 9.2f, -4f), new Vector3(2.5f, 0.8f, 1f), CartoonMaterialLibrary.GetEmissive("SirenBlue", Color.cyan, Color.cyan));

            // 5. Hospital (X: -22, Z: -22)
            GameObject hospital = CreateCartoonBuilding("CityHospital", new Vector3(-22f, 0f, -22f), new Vector3(15f, 10f, 12f), wallWhite, redMat, glassGlow);
            CreateBox("HospitalCrossV", hospital.transform, new Vector3(0f, 7.2f, 6.1f), new Vector3(0.8f, 2.6f, 0.25f), redMat);
            CreateBox("HospitalCrossH", hospital.transform, new Vector3(0f, 7.2f, 6.1f), new Vector3(2.6f, 0.8f, 0.25f), redMat);

            // 6. School (X: +24, Z: +52)
            GameObject school = CreateCartoonBuilding("JaduiPublicSchool", new Vector3(24f, 0f, 52f), new Vector3(18f, 7.5f, 12f), wallYellow, redMat, glassGlow);
            CreateBox("SchoolClockTower", school.transform, new Vector3(0f, 10f, -3f), new Vector3(4f, 5f, 4f), wallOrange);

            // 7. Garage Hub (X: -28, Z: -10)
            GameObject garageHub = new GameObject("CityGarageHub");
            garageHub.transform.SetParent(worldRoot, false);
            garageHub.transform.position = new Vector3(-28f, 0f, -10f);
            CreateBox("GarageBuilding", garageHub.transform, new Vector3(-6f, 2.5f, 0f), new Vector3(8f, 5f, 10f), wallBlue);
            CreateBox("GaragePad", garageHub.transform, new Vector3(3f, 0.05f, 0f), new Vector3(7f, 0.1f, 8f), darkRoof);

            GameObject spawnPt = new GameObject("GarageSpawnPoint");
            spawnPt.transform.SetParent(worldRoot, false);
            spawnPt.transform.position = new Vector3(-25f, 0.4f, -10f);
            spawnPt.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            garageVehicleSpawnPoint = spawnPt.transform;

            GameObject garageTrigger = new GameObject("GarageInteract");
            garageTrigger.transform.SetParent(garageHub.transform, false);
            garageTrigger.transform.localPosition = new Vector3(-1.5f, 1f, 0f);
            BoxCollider gCol = garageTrigger.AddComponent<BoxCollider>();
            gCol.isTrigger = true;
            gCol.size = new Vector3(4f, 3f, 4f);
            ShopInteractable gShop = garageTrigger.AddComponent<ShopInteractable>();
            gShop.shopName = "City Garage";
            gShop.isGarageTerminal = true;
            CreateBeaconRing(garageTrigger.transform, new Color(0.2f, 0.82f, 1f));
        }

        private void BuildSmallVillage()
        {
            Material cottageWall = CartoonMaterialLibrary.GetSolid("VillageWall", new Color(0.96f, 0.88f, 0.72f));
            Material thatchRoof = CartoonMaterialLibrary.GetSolid("VillageRoof", new Color(0.84f, 0.36f, 0.18f));
            Material woodMat = CartoonMaterialLibrary.GetSolid("VillageWood", new Color(0.55f, 0.34f, 0.18f));
            Material cropGreen = CartoonMaterialLibrary.GetSolid("VillageCrop", new Color(0.45f, 0.82f, 0.24f));

            Vector3[] cottagePositions =
            {
                new Vector3(-92f, 0f, -88f),
                new Vector3(-114f, 0f, -88f),
                new Vector3(-92f, 0f, -52f),
                new Vector3(-116f, 0f, -52f),
                new Vector3(-134f, 0f, -70f)
            };

            for (int i = 0; i < cottagePositions.Length; i++)
            {
                GameObject cottage = new GameObject("VillageCottage_" + i);
                cottage.transform.SetParent(worldRoot, false);
                cottage.transform.position = cottagePositions[i];

                CreateBox("Walls", cottage.transform, new Vector3(0f, 2f, 0f), new Vector3(7f, 4f, 7f), cottageWall);
                GameObject roof = CreateBox("Roof", cottage.transform, new Vector3(0f, 4.9f, 0f), new Vector3(7.8f, 1.8f, 7.8f), thatchRoof);
                roof.transform.localRotation = Quaternion.Euler(0, 45f, 0);
                CreateBox("Door", cottage.transform, new Vector3(0f, 1.2f, 3.55f), new Vector3(1.4f, 2.4f, 0.2f), woodMat);
            }

            // Village Farm Plots & Fences
            for (int f = 0; f < 3; f++)
            {
                CreateBox("FarmPlot_" + f, worldRoot, new Vector3(-95f - f * 12f, 0.08f, -112f), new Vector3(9f, 0.16f, 14f), cropGreen);
            }

            // Village Well
            GameObject well = new GameObject("VillageWell");
            well.transform.SetParent(worldRoot, false);
            well.transform.position = new Vector3(-104f, 0f, -70f);
            CreateCylinder("WellBase", well.transform, new Vector3(0f, 0.6f, 0f), new Vector3(2.6f, 0.6f, 2.6f), woodMat);
            CreateBox("WellRoof", well.transform, new Vector3(0f, 2.6f, 0f), new Vector3(2.8f, 0.4f, 2.8f), thatchRoof);
        }

        private void BuildRacingArea()
        {
            Material trackMat = CartoonMaterialLibrary.GetRoadMaterial();
            Material curbRed = CartoonMaterialLibrary.GetSolid("RaceCurbRed", new Color(0.95f, 0.18f, 0.18f));
            Material checkerMat = CartoonMaterialLibrary.GetCheckeredRaceMaterial();
            Material standMat = CartoonMaterialLibrary.GetSolid("RaceStand", new Color(0.28f, 0.56f, 0.94f));

            GameObject race = new GameObject("RacingArea");
            race.transform.SetParent(worldRoot, false);
            race.transform.position = new Vector3(-110f, 0f, 102f);

            // Rectangular Loop Track (Straightaways + Curves)
            CreateRoadInParent("TrackSouth", race.transform, new Vector3(0f, 0.04f, -32f), new Vector3(68f, 0.08f, 12f), trackMat);
            CreateRoadInParent("TrackNorth", race.transform, new Vector3(0f, 0.04f, 32f), new Vector3(68f, 0.08f, 12f), trackMat);
            CreateRoadInParent("TrackWest", race.transform, new Vector3(-34f, 0.042f, 0f), new Vector3(12f, 0.08f, 76f), trackMat);
            CreateRoadInParent("TrackEast", race.transform, new Vector3(34f, 0.042f, 0f), new Vector3(12f, 0.08f, 76f), trackMat);

            // Start/Finish Checkered Strip & Arch
            CreateBox("FinishStrip", race.transform, new Vector3(0f, 0.09f, -32f), new Vector3(3.5f, 0.03f, 12f), checkerMat);
            CreateBox("ArchPillarL", race.transform, new Vector3(0f, 3.2f, -38.5f), new Vector3(1.2f, 6.4f, 1.2f), curbRed);
            CreateBox("ArchPillarR", race.transform, new Vector3(0f, 3.2f, -25.5f), new Vector3(1.2f, 6.4f, 1.2f), curbRed);
            CreateBox("ArchBanner", race.transform, new Vector3(0f, 6.2f, -32f), new Vector3(1.8f, 1.4f, 14.2f), checkerMat);

            // Grandstand
            CreateBox("GrandstandBase", race.transform, new Vector3(0f, 2f, -47f), new Vector3(36f, 4f, 8f), standMat);
        }

        private void BuildParksAndPlaygrounds()
        {
            Material treeTrunk = CartoonMaterialLibrary.GetSolid("TreeTrunk", new Color(0.52f, 0.32f, 0.16f));
            Material treeLeaf = CartoonMaterialLibrary.GetSolid("TreeLeaf", new Color(0.18f, 0.72f, 0.28f));
            Material slideYellow = CartoonMaterialLibrary.GetSolid("PlaygroundYellow", new Color(0.98f, 0.78f, 0.16f));
            Material parkBench = CartoonMaterialLibrary.GetSolid("ParkBench", new Color(0.65f, 0.38f, 0.18f));
            Material waterMat = CartoonMaterialLibrary.GetTransparent("ParkFountain", new Color(0.2f, 0.8f, 0.98f, 0.8f));

            GameObject park = new GameObject("CentralParkAndPlayground");
            park.transform.SetParent(worldRoot, false);
            park.transform.position = new Vector3(0f, 0f, 36f);

            // Fountain Centerpiece
            CreateCylinder("ParkFountainRim", park.transform, new Vector3(0f, 0.35f, 0f), new Vector3(6.5f, 0.35f, 6.5f), CartoonMaterialLibrary.GetSolid("ParkStone", Color.white));
            CreateCylinder("ParkFountainWater", park.transform, new Vector3(0f, 0.62f, 0f), new Vector3(5.6f, 0.15f, 5.6f), waterMat);

            // Playground Slide
            GameObject slide = new GameObject("CartoonSlide");
            slide.transform.SetParent(park.transform, false);
            slide.transform.localPosition = new Vector3(-11f, 0f, 6f);
            CreateBox("SlideTower", slide.transform, new Vector3(0f, 1.5f, 0f), new Vector3(1.6f, 3f, 1.6f), slideYellow);
            GameObject chute = CreateBox("SlideChute", slide.transform, new Vector3(0f, 1.3f, 2.2f), new Vector3(1.1f, 0.2f, 3.6f), CartoonMaterialLibrary.GetSolid("SlideRed", Color.red));
            chute.transform.localRotation = Quaternion.Euler(32f, 0f, 0f);

            // Benches
            CreateBox("Bench1", park.transform, new Vector3(7f, 0.45f, 0f), new Vector3(0.8f, 0.5f, 2.6f), parkBench);
            CreateBox("Bench2", park.transform, new Vector3(-7f, 0.45f, 0f), new Vector3(0.8f, 0.5f, 2.6f), parkBench);

            // Scattered Cartoon Trees across Park, City & Village
            Vector3[] treeSpots =
            {
                new Vector3(-14f, 0f, 44f), new Vector3(14f, 0f, 44f),
                new Vector3(-14f, 0f, 28f), new Vector3(14f, 0f, 28f),
                new Vector3(-36f, 0f, 48f), new Vector3(38f, 0f, 10f),
                new Vector3(38f, 0f, -15f), new Vector3(-84f, 0f, -64f),
                new Vector3(-124f, 0f, -64f), new Vector3(-84f, 0f, -96f),
                new Vector3(88f, 0f, 25f), new Vector3(88f, 0f, -25f)
            };

            for (int i = 0; i < treeSpots.Length; i++)
            {
                GameObject tree = new GameObject("CartoonTree_" + i);
                tree.transform.SetParent(worldRoot, false);
                tree.transform.position = treeSpots[i];
                CreateCylinder("Trunk", tree.transform, new Vector3(0f, 1.5f, 0f), new Vector3(0.65f, 1.5f, 0.65f), treeTrunk);
                GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Leaves";
                crown.transform.SetParent(tree.transform, false);
                crown.transform.localPosition = new Vector3(0f, 3.8f, 0f);
                crown.transform.localScale = new Vector3(3.4f, 3.2f, 3.4f);
                crown.GetComponent<Renderer>().sharedMaterial = treeLeaf;
            }
        }

        private void SpawnInitialWorldVehicles()
        {
            // Spawn all 6 vehicle types around the open world so player can test & drive them!
            VehicleFactory.SpawnVehicle(VehicleType.CityCar, new Vector3(-8f, 0.4f, -12f), Quaternion.Euler(0, 90, 0), CartoonMaterialLibrary.GetVehiclePaintColor(0), worldRoot);
            VehicleFactory.SpawnVehicle(VehicleType.Scooter, new Vector3(8f, 0.4f, -10f), Quaternion.Euler(0, -45, 0), CartoonMaterialLibrary.GetVehiclePaintColor(3), worldRoot);
            VehicleFactory.SpawnVehicle(VehicleType.SUV, new Vector3(16f, 0.4f, 12f), Quaternion.Euler(0, 180, 0), CartoonMaterialLibrary.GetVehiclePaintColor(2), worldRoot);
            VehicleFactory.SpawnVehicle(VehicleType.Motorcycle, new Vector3(-18f, 0.4f, 10f), Quaternion.Euler(0, 90, 0), CartoonMaterialLibrary.GetVehiclePaintColor(1), worldRoot);
            VehicleFactory.SpawnVehicle(VehicleType.Truck, new Vector3(-86f, 0.4f, -72f), Quaternion.Euler(0, 90, 0), CartoonMaterialLibrary.GetVehiclePaintColor(5), worldRoot);
            VehicleFactory.SpawnVehicle(VehicleType.SportsCar, new Vector3(-106f, 0.4f, 70f), Quaternion.Euler(0, 90, 0), CartoonMaterialLibrary.GetVehiclePaintColor(1), worldRoot);
            // Royal Mansion VIP Sports Car parked near Mansion Garage
            VehicleFactory.SpawnVehicle(VehicleType.SportsCar, new Vector3(102f, 0.4f, -24f), Quaternion.Euler(0, -90, 0), CartoonMaterialLibrary.GetVehiclePaintColor(2), worldRoot);
        }

        private void SpawnCollectibleCoins()
        {
            Vector3[] coinSpots =
            {
                new Vector3(0f, 1.1f, 8f),
                new Vector3(0f, 1.1f, 36f),
                new Vector3(58f, 1.5f, 0f),
                new Vector3(58f, 1.5f, -70f),
                new Vector3(-104f, 1.1f, -70f),
                new Vector3(-110f, 1.1f, 70f),
                new Vector3(94f, 1.2f, 0f),
                new Vector3(124f, 1.4f, 0f),
                new Vector3(141f, 1.3f, 24f),
                new Vector3(115f, 1.2f, 31f)
            };

            for (int i = 0; i < coinSpots.Length; i++)
            {
                string id = "world_coin_" + i;
                if (GameManager.Instance != null && GameManager.Instance.IsCollectibleCollected(id))
                    continue;

                GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                coin.name = "MagicCoin_" + i;
                coin.transform.SetParent(worldRoot, false);
                coin.transform.position = coinSpots[i];
                coin.transform.localScale = new Vector3(0.9f, 0.12f, 0.9f);
                coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                coin.GetComponent<Collider>().isTrigger = true;
                coin.GetComponent<Renderer>().sharedMaterial = CartoonMaterialLibrary.GetEmissive("MagicCoin", new Color(1f, 0.82f, 0.12f), new Color(0.6f, 0.42f, 0.02f));
                coin.tag = "Collectible";

                CollectibleItem item = coin.AddComponent<CollectibleItem>();
                item.collectibleId = id;
                item.coinReward = 50;
            }
        }

        private GameObject CreateCartoonBuilding(string name, Vector3 pos, Vector3 size, Material wallMat, Material roofMat, Material windowMat)
        {
            GameObject b = new GameObject(name);
            b.transform.SetParent(worldRoot, false);
            b.transform.position = pos;

            CreateBox("Body", b.transform, new Vector3(0f, size.y * 0.5f, 0f), size, wallMat);
            CreateBox("Roof", b.transform, new Vector3(0f, size.y + 0.3f, 0f), new Vector3(size.x + 0.8f, 0.6f, size.z + 0.8f), roofMat);
            CreateBox("WindowsFront", b.transform, new Vector3(0f, size.y * 0.55f, -size.z * 0.5f - 0.05f), new Vector3(size.x * 0.72f, size.y * 0.45f, 0.12f), windowMat);
            CreateBox("WindowsBack", b.transform, new Vector3(0f, size.y * 0.55f, size.z * 0.5f + 0.05f), new Vector3(size.x * 0.72f, size.y * 0.45f, 0.12f), windowMat);
            return b;
        }

        private void CreateRoad(string name, Vector3 pos, Vector3 size, Material roadMat, bool horizontal)
        {
            GameObject road = CreateBox(name, worldRoot, pos, size, roadMat);
            road.tag = "Road";
            if (horizontal)
            {
                // Rotate road UV/orientation cleanly for horizontal strips
                road.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                road.transform.localScale = new Vector3(size.z, size.y, size.x);
            }
        }

        private void CreateRoadInParent(string name, Transform parent, Vector3 localPos, Vector3 size, Material roadMat)
        {
            GameObject road = CreateBox(name, parent, localPos, size, roadMat);
            road.tag = "Road";
        }

        private void CreateBeaconRing(Transform parent, Color color)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "InteractBeacon";
            ring.transform.SetParent(parent, false);
            ring.transform.localPosition = new Vector3(0f, -0.88f, 0f);
            ring.transform.localScale = new Vector3(2.4f, 0.08f, 2.4f);
            Destroy(ring.GetComponent<Collider>());
            ring.GetComponent<Renderer>().sharedMaterial = CartoonMaterialLibrary.GetEmissive("Beacon_" + color.GetHashCode(), color, color * 0.8f);
        }

        private void CreateInvisibleWall(string name, Vector3 pos, Vector3 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(worldRoot, false);
            wall.transform.position = pos;
            BoxCollider col = wall.AddComponent<BoxCollider>();
            col.size = size;
        }

        private GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private GameObject CreateCylinder(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }
    }
}
