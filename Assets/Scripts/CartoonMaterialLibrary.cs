using System.Collections.Generic;
using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Creates and caches mobile-optimized cartoon materials and procedural textures
    /// so draw calls stay low and colors remain bright and polished across Android GPUs.
    /// </summary>
    public static class CartoonMaterialLibrary
    {
        private static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        public static Material GetSolid(string key, Color color, float smoothness = 0.35f, float metallic = 0.05f)
        {
            if (Cache.TryGetValue(key, out Material existing) && existing != null)
                return existing;

            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Mobile/Diffuse");

            Material mat = new Material(shader);
            mat.name = "Mat_" + key;
            mat.color = color;
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

            Cache[key] = mat;
            return mat;
        }

        public static Material GetEmissive(string key, Color baseColor, Color emissionColor)
        {
            if (Cache.TryGetValue(key, out Material existing) && existing != null)
                return existing;

            Material mat = new Material(GetSolid(key + "_base", baseColor, 0.5f, 0.1f));
            mat.name = "Mat_" + key;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor);
            Cache[key] = mat;
            return mat;
        }

        public static Material GetTransparent(string key, Color color)
        {
            if (Cache.TryGetValue(key, out Material existing) && existing != null)
                return existing;

            Shader shader = Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.name = "Mat_" + key;
            mat.color = color;
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.85f);

            Cache[key] = mat;
            return mat;
        }

        public static Material GetRoadMaterial()
        {
            const string key = "AsphaltRoad";
            if (Cache.TryGetValue(key, out Material existing) && existing != null)
                return existing;

            Texture2D tex = new Texture2D(128, 128, TextureFormat.RGBA32, true);
            Color asphalt = new Color(0.20f, 0.22f, 0.26f);
            Color lineYellow = new Color(0.98f, 0.82f, 0.20f);
            Color edgeWhite = new Color(0.92f, 0.94f, 0.96f);

            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    Color c = asphalt;
                    if (x < 5 || x >= 123) c = edgeWhite;
                    else if (x >= 61 && x <= 66 && (y % 32) < 18) c = lineYellow;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Repeat;

            Material mat = new Material(Shader.Find("Standard"));
            mat.name = "Mat_AsphaltRoad";
            mat.mainTexture = tex;
            mat.SetFloat("_Glossiness", 0.15f);
            Cache[key] = mat;
            return mat;
        }

        public static Material GetCheckeredRaceMaterial()
        {
            const string key = "RaceCheckered";
            if (Cache.TryGetValue(key, out Material existing) && existing != null)
                return existing;

            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, true);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    bool white = ((x / 16) + (y / 16)) % 2 == 0;
                    tex.SetPixel(x, y, white ? Color.white : new Color(0.12f, 0.12f, 0.14f));
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Point;

            Material mat = new Material(Shader.Find("Standard"));
            mat.name = "Mat_RaceCheckered";
            mat.mainTexture = tex;
            Cache[key] = mat;
            return mat;
        }

        public static Material GetGrassMaterial()
        {
            const string key = "CartoonGrass";
            if (Cache.TryGetValue(key, out Material existing) && existing != null)
                return existing;

            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, true);
            Color g1 = new Color(0.28f, 0.72f, 0.34f);
            Color g2 = new Color(0.32f, 0.77f, 0.38f);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    bool alt = ((x / 8) + (y / 8)) % 2 == 0;
                    tex.SetPixel(x, y, alt ? g1 : g2);
                }
            }
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Repeat;

            Material mat = new Material(Shader.Find("Standard"));
            mat.name = "Mat_CartoonGrass";
            mat.mainTexture = tex;
            mat.SetFloat("_Glossiness", 0.08f);
            Cache[key] = mat;
            return mat;
        }

        public static Color GetVehiclePaintColor(int index)
        {
            Color[] palette =
            {
                new Color(0.12f, 0.56f, 0.96f), // Jadui Royal Blue
                new Color(0.95f, 0.24f, 0.24f), // Racing Red
                new Color(0.98f, 0.76f, 0.12f), // Golden Yellow
                new Color(0.18f, 0.80f, 0.44f), // Emerald Mint
                new Color(0.62f, 0.28f, 0.92f), // Magic Purple
                new Color(0.96f, 0.97f, 0.99f)  // Pearl White
            };
            return palette[Mathf.Clamp(index, 0, palette.Length - 1)];
        }
    }
}
