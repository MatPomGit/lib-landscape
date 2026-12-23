# Obsługa

1. Create > Landscape > Fictional Landscape Preset; wybierz seed, styl, liczbę kafli, rozdzielczość i rozmiar. Opcjonalnie wskaż własny legalny TerrainLayer/terrainMaterial, prefabrykaty roślinności, punkty ścieżki z materiałem oraz płaszczyznę wody z materiałem.
2. Zaznacz preset. Tools > Landscape > Generate Selected. Unity zapisze niezależną scenę i kopię presetu w Assets/GeneratedLandscapes/GUID. Otwórz Landscape.unity. Kamera i światło pokazowe są statyczne; bez licencjonowanych materiałów, roślin i wody wynik jest neutralnym szkicem. Pasujący seed i parametry ustalają wysokości i losowanie dekoracji, nie gwarantują identycznego renderowania na GPU.
3. Dopracuj własne materiały, światło i widok. Ścieżka to prosty wizualny mesh przez ręcznie wskazane punkty, nie narzędzie trasowania. Woda jest płaszczyzną, nie symulacją. KISS: bez dodatkowych pakietów. 
4. Windows: `& $UnityExe -batchmode -quit -projectPath $ProjectPath -executeMethod MatPom.Landscape.Editor.LandscapeBuilder.GenerateFromCommandLine -logFile $LogPath`. Opcjonalnie dopisz `-landscapePreset Assets/...asset`. Bez parametru powstaje neutralny krajobraz z kamerą i światłem. W logu znajdziesz ścieżkę. Nie uruchamiaj podczas Play Mode.

Kolejne próby nie nadpisują scen. Przerwany przebieg może zostawić niekompletny odrębny katalog; sprawdź ręcznie. Odbiór: czysty import Unity, testy EditMode, neutralna scena, ręczna kontrola granic kafli, dekoracji i światła. NOT_RUN.
