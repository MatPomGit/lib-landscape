# ROADMAP

Plan pierwszego stabilnego wydania, 2026-12-24. Stan źródła: UPM 0.1.0, Unity 6000.7.1f1. Fikcyjne krajobrazy do kompozycji obrazu: Terrain, dekoracyjne ścieżki, roślinność, woda. Materiały są przekazywane jako referencje.

Potwierdzono 6/6 testów EditMode w konsumenckim CI Studio na Linux/llvmpipe; wskazany pin 12dcefa ma identyczne drzewo jak sprawdzony main. Odbiór Windows/GPU nie jest potwierdzony. Nie oznacza to wydania.

Kryteria realizuj w kolejności; zadania w Issues, wydania w Milestones. Oznacz [x] wyłącznie po potwierdzeniu i podaj dowód. Postęp: `python scripts/roadmap_progress.py` mierzy udział spełnionych kryteriów, nie nakład ani jakość. [Wspólny plan Studio](https://github.com/MatPomGit/unity-studio/blob/main/ROADMAP.md). Bez duplikowania API ani zbędnych zależności.

## M0 Koncepcja

- [x] M0.1 Cel, odbiorca i granice pakietu opisane w README i architekturze. | evidence: https://github.com/MatPomGit/lib-landscape/commit/b2ae97e3f929465aac16aee8ed85899aa63a1ba9
- [ ] M0.2 Zatwierdź kryterium MVP: 2 × 2 przylegające kafle i scena ogrodowa odtwarzane z zapisanego presetu/ziarna, bez zmian istniejących zasobów.

## M1 Architektura

- [x] M1.1 Bramki statyczne scaffold, budżety dokumentacji i regresje Pythona ukończone na bazowym SHA. | evidence: https://github.com/MatPomGit/lib-landscape/actions/runs/51491925173
- [ ] M1.2 Utrzymaj LandscapePreset/LandscapeBuilder; jawna skala i ziarno, ograniczone kafle, brak zewnętrznych usług i danych geograficznych.

## M2 MVP

- [ ] M2.1 Wygeneruj 2 × 2 kafle, preset, ścieżkę, roślinność i wodę. Sprawdź granice wysokości na sąsiadach w Unity.
- [ ] M2.2 Wygeneruj ponownie z identycznym presetem/ziarnem w odrębnym katalogu. Porównaj dane wysokości i dekoracji (liczbę/pozycje i parametry), zachowaj źródłowy preset oraz poprzednie assety. Nie wymagaj identycznych GUID ani pikseli.

## M3 Implementacja

- [x] M3.1 Bazowy zestaw 6 testów Unity EditMode przechodzi w konsumenckim CI na Linux/llvmpipe. | evidence: https://github.com/MatPomGit/unity-studio/actions/runs/51492852111
- [ ] M3.2 Rozbuduj artystyczne warstwy podłoża, własne legalne drzewa/trawy, maski gęstości i wizualne warianty roślinności; zachowaj ograniczenia pamięci.
- [ ] M3.3 Wprowadź czytelne presety bliskiego i dalszego planu, uproszczone modele roślin i podgląd; test zszycia, granic i błędnych parametrów.

## M4 Walidacja

- [ ] M4.1 Odbierz neutralną scenę szerokiego krajobrazu w Studio. Sprawdź szwy, z-fighting, przejścia LOD, cienie i odbicia w ujęciach Draft/Film.
- [ ] M4.2 Zmierz pamięć, czas generowania i czas kadru z identycznego ujęcia; zmieniaj budżety tylko na podstawie pomiarów Andromedy.
- [ ] M4.3 Sprawdź zależności przechodnie, licencje, prawa do dystrybucji i pochodzenie zasobów; lokalne prawo użycia przed importem. Zachowaj dane prywatne lokalnie.

## M5 Użyteczność

- [ ] M5.1 Przygotuj trzy zapisy presetów: ogród, wzgórza i otwarty krajobraz. Przekazuj kompozycję Studio bez kopiowania generatora.
- [ ] M5.2 Użytkownik może zmieniać ziarno, warstwy, roślinność i kompozycję ręcznie, bez utraty własnych poprzednich scen.

## M6 Stabilizacja

- [ ] M6.1 Czysta instalacja kandydata na dokładnym pinie w Studio; pełne adekwatne regresje, publiczne API, SemVer, migracja i kompatybilność od aktualnego pinu. Bez zmian historycznych snapshotów.
- [ ] M6.2 Zamknij rzeczywiste regresje, przeprowadź niezależny review exact HEAD, audyt przechodnich zależności/licencji i przygotuj hash identyfikowalnego artefaktu przed wydaniem.

## M7 Wydanie stabilne

- [ ] M7.1 Po osobnej autoryzacji stabilny artefakt jest faktycznie dostępny z identyfikatorem i zweryfikowaną sumą kontrolną.
- [ ] M7.2 Czysta instalacja pakietu i odbiór docelowej sceny Studio po przypięciu nowej wersji przechodzą.

## Kierunek po MVP

Po odbiorze zwiększ obszar widoczny kompozycyjnie wyłącznie warunkowo względem pamięci i wizerunku. Nie wprowadzaj GIS, routingu, nawigacji ani symulacji ruchu.

Publikacja tylko po odbiorze M6, prawach do dystrybucji i zgodzie właściciela.
