# Testy

CI: Python unittest, walidacja metadanych i dokumentacji. Unity EditMode w pakiecie testuje zakres i deterministyczność trzech presetów, ciągłość granic kafli i walidację limitów i odrzucanie nietrwałych lub niepasywnych prefabów. Test integracyjny EditMode sprawdza generowanie sceny oraz trwałych warstw, ścieżki i pasywnego prefabu demonstracyjnego. Dodaj com.matpom.landscape do testables manifestu odbiorcy i uruchom Test Runner. Import i zapis bazowej sceny/assetów potwierdzono w Linux; odbiór Windows/GPU i wizualny NOT_RUN.

Bazowy test konsumenta: 6/6 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Log CI Studio](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111).

Test regresyjny sprawdza rejestrację wbudowanych modułów Terrain i Terrain Physics w projekcie odbiorcy. Generator nadal usuwa collidery z dekoracji; teren ma być widoczny podczas nagrywania. Odbiór rzeczywistej klatki Windows pozostaje osobny.
