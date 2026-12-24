# MatPom Landscape

Biblioteka UPM 0.1.0 do artystycznego tworzenia fikcyjnych krajobrazów w Unity 6.7. Autor: Mateusz Pomianek. Trzy proceduralne presety i łączone kafle Terrain, dekoracyjna ścieżka z ręcznie wskazanych punktów, własne materiały i roślinność, opcjonalna wizualna płaszczyzna wody. Domyślna scena demonstracyjna zawiera dwie proceduralne warstwy podłoża, ścieżkę, drzewka i stylizowaną płaszczyznę wody. Każde generowanie odrębnej sceny zapisuje również kopię presetu. Bez pobierania danych, nawigacji i symulacji.

[Instalacja](docs/installation.md) · [Obsługa](docs/runbook.md) · [API](docs/contracts.md) · [Roadmapa](ROADMAP.md).

Walidacja: `python scripts/validate_repository.py --phase scaffold`, `python -m unittest discover -s tests -v`. Bazowy test konsumenta: 6/6 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Dowód](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111). Brak wydania.
