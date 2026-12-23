# Kontrakty

LandscapePreset: seed, style Rolling/Hills/Plateau, tilesX/tilesZ (1–4), tileSize (100–2048 jednostek Unity), height (1–1000), heightResolution 129/257/513. Opcjonalny TerrainLayer i materiał terenu; vegetationPrefabs (jawne legalne zasoby), vegetationCount (0–1000 prób); decorativePath (0 albo 2–256 punktów XZ w obrębie fikcyjnego terenu), pathWidth, pathMaterial; water, waterHeight [0,1], waterMaterial. Płaszczyzna wody i ścieżka są wyłącznie dekoracyjne.

LandscapeBuilder.Validate odrzuca błędne parametry. Height01 daje znormalizowaną wysokość; Heightmap zwraca macierz [z,x] dla kafla z wspólną granicą sąsiadów. Generate(preset) w Edit Mode zapisuje nową scenę i kopię presetu, zwraca ścieżkę. GenerateSelected używa zaznaczonego presetu, GenerateFromCommandLine opcjonalnego argumentu -landscapePreset; jego brak oznacza neutralny preset wbudowany. Nie nadpisuje poprzednich katalogów. 
