using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MatPom.Landscape.Editor
{
    public static class LandscapeBuilder
    {
        public const string Output = "Assets/GeneratedLandscapes";

        public static void Validate(LandscapePreset p)
        {
            if (!p || p.tilesX < 1 || p.tilesX > 4 || p.tilesZ < 1 || p.tilesZ > 4 ||
                !Finite(p.tileSize) || p.tileSize < 100 || p.tileSize > 2048 ||
                !Finite(p.height) || p.height < 1 || p.height > 1000 ||
                !new[] { 129, 257, 513 }.Contains(p.heightResolution) ||
                !Enum.IsDefined(typeof(LandscapeStyle), p.style) ||
                p.vegetationCount < 0 || p.vegetationCount > 1000)
                throw new ArgumentException("Invalid landscape preset or resource limits.");
            if (p.vegetationCount > 0 && (p.vegetationPrefabs == null || p.vegetationPrefabs.Length == 0 ||
                p.vegetationPrefabs.Any(x => !IsVisualPrefab(x))))
                throw new ArgumentException("Assign persistent, visual-only prefab assets without scripts or non-visual components.");
            var points = p.decorativePath ?? Array.Empty<Vector2>();
            if (points.Length > 256 || points.Length == 1 || points.Any(x =>
                !Finite(x.x) || !Finite(x.y) || x.x < 0 || x.x > p.tileSize * p.tilesX ||
                x.y < 0 || x.y > p.tileSize * p.tilesZ))
                throw new ArgumentException("Provide at least two valid decorative path points or leave empty.");
            if (points.Length > 0 && (!p.pathMaterial || !Finite(p.pathWidth) || p.pathWidth < 0.1f || p.pathWidth > 50))
                throw new ArgumentException("Assign a path material and valid width.");
            for (int i = 1; i < points.Length; i++)
                if ((points[i] - points[i - 1]).sqrMagnitude < 0.01f)
                    throw new ArgumentException("Adjacent path points must differ.");
            if (p.water && (!p.waterMaterial || !Finite(p.waterHeight) || p.waterHeight < 0 || p.waterHeight > 1))
                throw new ArgumentException("Assign a visual water material and normalized height.");
        }

        // Accept only passive visual prefab roots. No user scripts, animation or physics.
        public static bool IsVisualPrefab(GameObject prefab)
        {
            if (!prefab || !AssetDatabase.Contains(prefab) ||
                PrefabUtility.GetPrefabAssetType(prefab) == PrefabAssetType.NotAPrefab ||
                AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GetAssetPath(prefab)) != prefab)
                return false;
            return prefab.GetComponentsInChildren<Component>(true).All(component => component &&
                (component is Transform || component is MeshFilter || component is MeshRenderer ||
                 component is SkinnedMeshRenderer || component is LODGroup));
        }

        static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);

        static float Hash(int x, int z, int seed)
        {
            unchecked
            {
                uint h = (uint)x * 374761393u + (uint)z * 668265263u + (uint)seed * 2246822519u;
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0x00ffffff) / 16777215f;
            }
        }

        static float Noise(float x, float z, int seed)
        {
            int ix = Mathf.FloorToInt(x), iz = Mathf.FloorToInt(z);
            float a = x - ix, b = z - iz;
            a = a * a * (3 - 2 * a);
            b = b * b * (3 - 2 * b);
            return Mathf.Lerp(Mathf.Lerp(Hash(ix, iz, seed), Hash(ix + 1, iz, seed), a),
                Mathf.Lerp(Hash(ix, iz + 1, seed), Hash(ix + 1, iz + 1, seed), a), b);
        }

        // Continuous, fictional artistic height function; no real-world data.
        public static float Height01(LandscapePreset p, float x, float z)
        {
            float u = x / p.tileSize, v = z / p.tileSize;
            float baseShape = Noise(u, v, p.seed) * 0.70f + Noise(u * 3, v * 3, p.seed) * 0.22f +
                Noise(u * 8, v * 8, p.seed) * 0.08f;
            return p.style switch
            {
                LandscapeStyle.Rolling => 0.2f + 0.55f * baseShape,
                LandscapeStyle.Hills => Mathf.Clamp01(baseShape * 1.15f),
                LandscapeStyle.Plateau => Mathf.SmoothStep(0.25f, 0.75f, baseShape),
                _ => throw new ArgumentOutOfRangeException(nameof(p.style))
            };
        }

        public static float[,] Heightmap(LandscapePreset p, int tileX, int tileZ)
        {
            Validate(p);
            if (tileX < 0 || tileX >= p.tilesX || tileZ < 0 || tileZ >= p.tilesZ)
                throw new ArgumentOutOfRangeException(nameof(tileX));
            int n = p.heightResolution;
            var result = new float[n, n];
            for (int z = 0; z < n; z++)
                for (int x = 0; x < n; x++)
                    result[z, x] = Height01(p, (tileX + x / (float)(n - 1)) * p.tileSize,
                        (tileZ + z / (float)(n - 1)) * p.tileSize);
            return result;
        }

        [MenuItem("Tools/Landscape/Generate Selected")]
        public static void GenerateSelected()
        {
            var preset = Selection.activeObject as LandscapePreset;
            if (!preset) throw new ArgumentException("Select a Landscape Preset asset.");
            Debug.Log("Generated landscape: " + Generate(preset));
        }

        public static void GenerateFromCommandLine()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-landscapePreset");
            if (i < 0)
            {
                var defaults = ScriptableObject.CreateInstance<LandscapePreset>();
                try { Debug.Log("Generated landscape: " + Generate(defaults)); }
                finally { UnityEngine.Object.DestroyImmediate(defaults); }
                return;
            }
            if (i + 1 >= args.Length || !args[i + 1].StartsWith("Assets/", StringComparison.Ordinal))
                throw new ArgumentException("Specify -landscapePreset Assets/...asset");
            var preset = AssetDatabase.LoadAssetAtPath<LandscapePreset>(args[i + 1]);
            Debug.Log("Generated landscape: " + Generate(preset));
        }

        public static string Generate(LandscapePreset p)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Generate in Edit Mode.");
            Validate(p);
            if (!AssetDatabase.IsValidFolder(Output) &&
                string.IsNullOrEmpty(AssetDatabase.CreateFolder("Assets", "GeneratedLandscapes")))
                throw new IOException("Cannot create landscape output root.");
            string name = Guid.NewGuid().ToString("N");
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(Output, name)))
                throw new IOException("Cannot create landscape output folder.");
            string folder = Output + "/" + name;
            AssetDatabase.CreateAsset(UnityEngine.Object.Instantiate(p), folder + "/Preset.asset");
            var original = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                if (!SceneManager.SetActiveScene(scene)) throw new InvalidOperationException("Cannot activate output scene.");
                var root = new GameObject("Fictional Landscape");
                var tiles = new Terrain[p.tilesX, p.tilesZ];
                for (int z = 0; z < p.tilesZ; z++)
                    for (int x = 0; x < p.tilesX; x++)
                    {
                        var data = new TerrainData { heightmapResolution = p.heightResolution,
                            size = new Vector3(p.tileSize, p.height, p.tileSize) };
                        data.SetHeights(0, 0, Heightmap(p, x, z));
                        if (p.terrainLayer)
                        {
                            data.terrainLayers = new[] { p.terrainLayer };
                            int n = data.alphamapResolution;
                            var weight = new float[n, n, 1];
                            for (int j = 0; j < n; j++) for (int k = 0; k < n; k++) weight[j, k, 0] = 1;
                            data.SetAlphamaps(0, 0, weight);
                        }
                        AssetDatabase.CreateAsset(data, folder + $"/Terrain-{x}-{z}.asset");
                        var tile = Terrain.CreateTerrainGameObject(data);
                        tile.name = $"Terrain {x}-{z}";
                        UnityEngine.Object.DestroyImmediate(tile.GetComponent<TerrainCollider>());
                        tile.transform.SetParent(root.transform, false);
                        tile.transform.localPosition = new Vector3(x * p.tileSize, 0, z * p.tileSize);
                        var terrain = tile.GetComponent<Terrain>();
                        if (p.terrainMaterial) terrain.materialTemplate = p.terrainMaterial;
                        tiles[x, z] = terrain;
                    }
                for (int z = 0; z < p.tilesZ; z++)
                    for (int x = 0; x < p.tilesX; x++)
                        tiles[x, z].SetNeighbors(x > 0 ? tiles[x - 1, z] : null,
                            z + 1 < p.tilesZ ? tiles[x, z + 1] : null,
                            x + 1 < p.tilesX ? tiles[x + 1, z] : null, z > 0 ? tiles[x, z - 1] : null);
                AddVegetation(p, root, scene, tiles);
                AddDecorations(p, root, folder, tiles);
                var light = new GameObject("Showcase Light");
                light.transform.SetParent(root.transform, false);
                light.transform.localRotation = Quaternion.Euler(40, -35, 0);
                light.AddComponent<Light>().type = LightType.Directional;
                var cam = new GameObject("Showcase Camera") { tag = "MainCamera" };
                cam.transform.SetParent(root.transform, false);
                float width = p.tilesX * p.tileSize, length = p.tilesZ * p.tileSize;
                cam.transform.localPosition = new Vector3(width * 0.5f, p.height + length * 0.22f, -length * 0.2f);
                cam.transform.LookAt(new Vector3(width * 0.5f, p.height * 0.3f, length * 0.5f));
                cam.AddComponent<Camera>().farClipPlane = Mathf.Max(width, length) * 2 + p.height;
                string scenePath = folder + "/Landscape.unity";
                if (!EditorSceneManager.SaveScene(scene, scenePath)) throw new IOException("Cannot save landscape.");
                return scenePath;
            }
            finally
            {
                try { if (original.IsValid() && original.isLoaded) SceneManager.SetActiveScene(original); }
                finally { if (scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene, true); }
            }
        }

        static float Surface(LandscapePreset p, Terrain[,] tiles, float x, float z)
        {
            x = Mathf.Clamp(x, 0, p.tilesX * p.tileSize);
            z = Mathf.Clamp(z, 0, p.tilesZ * p.tileSize);
            int i = Mathf.Min(Mathf.FloorToInt(x / p.tileSize), p.tilesX - 1);
            int j = Mathf.Min(Mathf.FloorToInt(z / p.tileSize), p.tilesZ - 1);
            return tiles[i,j].terrainData.GetInterpolatedHeight(x / p.tileSize - i, z / p.tileSize - j);
        }

        static void AddVegetation(LandscapePreset p, GameObject root, Scene scene, Terrain[,] tiles)
        {
            var group = new GameObject("Decorative Vegetation");
            group.transform.SetParent(root.transform, false);
            var random = new System.Random(p.seed);
            for (int i = 0; i < p.vegetationCount; i++)
            {
                float x = (float)random.NextDouble() * p.tilesX * p.tileSize;
                float z = (float)random.NextDouble() * p.tilesZ * p.tileSize;
                float y = Surface(p, tiles, x, z);
                if (p.water && y < p.waterHeight * p.height) continue;
                var prefab = p.vegetationPrefabs[random.Next(p.vegetationPrefabs.Length)];
                var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                if (!item) throw new InvalidOperationException("Cannot instantiate vegetation prefab.");
                item.transform.SetParent(group.transform, false);
                item.transform.localPosition = new Vector3(x, y, z);
                item.transform.localRotation = Quaternion.Euler(0, (float)random.NextDouble() * 360, 0);
            }
        }

        static void AddDecorations(LandscapePreset p, GameObject root, string folder, Terrain[,] tiles)
        {
            var points = p.decorativePath ?? Array.Empty<Vector2>();
            if (points.Length >= 2)
            {
                // Visual ribbons follow only the authored points; no route discovery or simulation.
                var vertices = new System.Collections.Generic.List<Vector3>();
                var uv = new System.Collections.Generic.List<Vector2>();
                var triangles = new System.Collections.Generic.List<int>();
                for (int i = 1; i < points.Length; i++)
                {
                    Vector2 delta = points[i] - points[i - 1];
                    Vector2 normal = new Vector2(-delta.y, delta.x).normalized * p.pathWidth * 0.5f;
                    int steps = Mathf.Clamp(Mathf.CeilToInt(delta.magnitude / 10f), 1, 128);
                    int start = vertices.Count;
                    for (int s = 0; s <= steps; s++)
                    {
                        Vector2 center = Vector2.Lerp(points[i - 1], points[i], s / (float)steps);
                        foreach (Vector2 point in new[] { center - normal, center + normal })
                            vertices.Add(new Vector3(point.x, Surface(p, tiles, point.x, point.y) + 0.08f, point.y));
                        uv.Add(new Vector2(0, s / (float)steps)); uv.Add(new Vector2(1, s / (float)steps));
                        if (s > 0)
                        {
                            int a = start + (s - 1) * 2;
                            triangles.AddRange(new[] { a, a + 1, a + 2, a + 1, a + 3, a + 2 });
                        }
                    }
                }
                var mesh = new Mesh { name = "Decorative Path", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals(); mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh, folder + "/DecorativePath.asset");
                var path = new GameObject("Decorative Path");
                path.transform.SetParent(root.transform, false);
                path.AddComponent<MeshFilter>().sharedMesh = mesh;
                path.AddComponent<MeshRenderer>().sharedMaterial = p.pathMaterial;
            }
            if (p.water)
            {
                var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
                plane.name = "Water (Visual Placeholder)";
                plane.transform.SetParent(root.transform, false);
                plane.transform.localPosition = new Vector3(p.tileSize * p.tilesX * 0.5f, p.waterHeight * p.height,
                    p.tileSize * p.tilesZ * 0.5f);
                plane.transform.localScale = new Vector3(p.tileSize * p.tilesX / 10f, 1, p.tileSize * p.tilesZ / 10f);
                plane.GetComponent<MeshRenderer>().sharedMaterial = p.waterMaterial;
                UnityEngine.Object.DestroyImmediate(plane.GetComponent<Collider>());
            }
        }
    }
}
