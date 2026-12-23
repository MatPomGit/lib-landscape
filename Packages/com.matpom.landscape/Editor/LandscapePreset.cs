using UnityEngine;

namespace MatPom.Landscape.Editor
{
    public enum LandscapeStyle { Rolling, Hills, Plateau }

    [CreateAssetMenu(menuName = "Landscape/Fictional Landscape Preset")]
    public sealed class LandscapePreset : ScriptableObject
    {
        public int seed = 42;
        public LandscapeStyle style = LandscapeStyle.Rolling;
        [Range(1, 4)] public int tilesX = 2, tilesZ = 2;
        [Min(100)] public float tileSize = 1000;
        [Min(1)] public float height = 180;
        public int heightResolution = 257;
        public TerrainLayer terrainLayer, accentTerrainLayer;
        public Material terrainMaterial;
        public GameObject[] vegetationPrefabs = System.Array.Empty<GameObject>();
        [Range(0, 1000)] public int vegetationCount = 0;
        public Vector2[] decorativePath = System.Array.Empty<Vector2>();
        [Min(0.1f)] public float pathWidth = 3;
        public Material pathMaterial;
        public bool water;
        [Range(0, 1)] public float waterHeight = 0.25f;
        public Material waterMaterial;
    }
}
