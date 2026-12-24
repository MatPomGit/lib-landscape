using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;

namespace MatPom.Landscape.Editor.Tests
{
    public sealed class LandscapeTests
    {
        LandscapePreset preset;
        [SetUp] public void Setup() => preset = ScriptableObject.CreateInstance<LandscapePreset>();
        [TearDown] public void TearDown() => Object.DestroyImmediate(preset);

        [TestCase(LandscapeStyle.Rolling)]
        [TestCase(LandscapeStyle.Hills)]
        [TestCase(LandscapeStyle.Plateau)]
        public void SharedEdgesRemainSeamlessAndDeterministic(LandscapeStyle style)
        {
            preset.style = style;
            preset.heightResolution = 129;
            var left = LandscapeBuilder.Heightmap(preset, 0, 0);
            var right = LandscapeBuilder.Heightmap(preset, 1, 0);
            var top = LandscapeBuilder.Heightmap(preset, 0, 1);
            var replay = LandscapeBuilder.Heightmap(preset, 0, 0);
            for (int i = 0; i < 129; i++)
            for (int j = 0; j < 129; j++)
            {
                Assert.That(left[i,j], Is.InRange(0f, 1f));
                Assert.AreEqual(left[i,j], replay[i,j]);
                if (j == 0) Assert.AreEqual(left[i,128], right[i,0]);
                if (i == 0) Assert.AreEqual(left[128,j], top[0,j]);
            }
        }

        [Test]
        public void TerrainModulesAreRegisteredInConsumer()
        {
            var names = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages()
                .Select(package => package.name).ToArray();
            Assert.Contains("com.unity.modules.terrain", names);
            Assert.Contains("com.unity.modules.terrainphysics", names);
        }

        [Test]
        public void ScatterRejectsNonPersistentAndNonVisualPrefabs()
        {
            string path = "Assets/VisualPrefabTest-" + System.Guid.NewGuid().ToString("N") + ".prefab";
            var obj = new GameObject("Decorative Object");
            try
            {
                Assert.IsFalse(LandscapeBuilder.IsVisualPrefab(obj));
                obj.AddComponent<MeshFilter>();
                obj.AddComponent<MeshRenderer>();
                var prefab = PrefabUtility.SaveAsPrefabAsset(obj, path);
                Assert.IsTrue(LandscapeBuilder.IsVisualPrefab(prefab));
                obj.AddComponent<BoxCollider>();
                prefab = PrefabUtility.SaveAsPrefabAsset(obj, path);
                Assert.IsFalse(LandscapeBuilder.IsVisualPrefab(prefab));
            }
            finally
            {
                Object.DestroyImmediate(obj);
                AssetDatabase.DeleteAsset(path);
            }
        }

        [Test]
        public void DemoProducesSceneAndReusableAssets()
        {
            if (!Shader.Find("Universal Render Pipeline/Lit") ||
                !Shader.Find("Universal Render Pipeline/Terrain/Lit")) Assert.Ignore("URP required.");
            var original = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            string temporaryScene = "Assets/LandscapeTest-" + System.Guid.NewGuid().ToString("N") + ".unity";
            bool temporarySave = string.IsNullOrEmpty(original.path);
            string folder = null;
            try
            {
                if (temporarySave)
                {
                    Assert.IsTrue(Application.isBatchMode, "Save the active scene before running this test interactively.");
                    Assert.IsTrue(UnityEditor.SceneManagement.EditorSceneManager.SaveScene(original, temporaryScene));
                }
                string scene = LandscapeBuilder.GenerateDemo();
                folder = scene.Substring(0, scene.LastIndexOf('/'));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(scene));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<TerrainLayer>(folder + "/Meadow.terrainlayer"));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<TerrainLayer>(folder + "/Earth.terrainlayer"));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Mesh>(folder + "/DecorativePath.asset"));
                Assert.IsTrue(LandscapeBuilder.IsVisualPrefab(AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/DemoTree.prefab")));
            }
            finally
            {
                if (folder != null) AssetDatabase.DeleteAsset(folder);
                if (temporarySave && AssetDatabase.LoadAssetAtPath<SceneAsset>(temporaryScene))
                {
                    UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                        UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
                        UnityEditor.SceneManagement.NewSceneMode.Single);
                    AssetDatabase.DeleteAsset(temporaryScene);
                }
            }
        }

        [Test]
        public void RejectsExcessResolutionAndMissingPrefab()
        {
            preset.heightResolution = 4097;
            Assert.Throws<System.ArgumentException>(() => LandscapeBuilder.Validate(preset));
            preset.heightResolution = 129;
            preset.vegetationCount = 1;
            Assert.Throws<System.ArgumentException>(() => LandscapeBuilder.Validate(preset));
        }
    }
}
