import json
import re
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


class PackageContract(unittest.TestCase):
    def test_upm(self):
        component = json.loads((ROOT / "config/component.json").read_text())
        package = ROOT / component["source_paths"][0]
        manifest = json.loads((package / "package.json").read_text())
        contract = json.loads((ROOT / "config/api.json").read_text())
        self.assertEqual(contract["name"], manifest["name"])
        self.assertIn("MatPom.Landscape.Editor.LandscapeBuilder.GenerateDemo", contract["public_entrypoints"])
        self.assertEqual(component["version"], manifest["version"])
        self.assertEqual(component["package_identifier"], manifest["name"])
        self.assertEqual({"com.unity.modules.terrain": "1.0.0",
                          "com.unity.modules.terrainphysics": "1.0.0"}, manifest["dependencies"])
        self.assertEqual(manifest["dependencies"],
                         {d["name"]: d["version"] for d in component["dependencies"]})
        self.assertIn("Pomianek", manifest["author"]["name"])
        self.assertFalse((package / "Runtime").exists())
        guids = set()
        for meta in package.rglob("*.meta"):
            guid = re.search(r"^guid: ([a-f0-9]{32})$", meta.read_text(), re.M).group(1)
            self.assertNotIn(guid, guids)
            guids.add(guid)
        for file in package.rglob("*.cs"):
            self.assertTrue(file.with_name(file.name + ".meta").is_file())
            self.assertIn("Editor", file.parts)
        for file in package.rglob("*.asmdef"):
            self.assertEqual(["Editor"], json.loads(file.read_text())["includePlatforms"])
        self.assertLessEqual(len((package / "README.md").read_text()), 10000)
