using NUnit.Framework;
using UnityEngine;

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
