# Dziennik weryfikacji — Notatnik

## 2026-12-10 — wpis wsteczny z budowy 2 (Moduł 3b)

- **Sprawdzone:** `dotnet build` po każdej z rund 1–5 oraz weryfikacja wygenerowanych plików `rundy/runda-1.md` do `rundy/runda-5.md` i `rundy/runda-1-powtorka.md` (5 kolejnych wpisów w `runda-4.md`, polskie znaki zachowane, najnowsza notatka na górze).
- **Przyjęte bez sprawdzenia (uczciwie):** Nie uruchamiałem wtedy ręcznie klikania wszystkich przycisków w żywym oknie po dodaniu podglądu klikniętej notatki (`OnNoteSelectionChanged`), nie sprawdzałem, co się stanie, gdy plik `notatki.md` jest zablokowany do odczytu przez inny program przed wejściem do bloku `try`, ani nie testowałem bardzo długich, kilkustronicowych notatek.
- **Nie wiadomo (na tamten moment):** Czy `BuildPrependedMarkdown` rzuci nieobsłużony wyjątek przed blokiem `try`, jeśli inny proces zablokuje `notatki.md` na wyłączność.

## 2026-12-17 — weryfikacja notatnika (Zadanie 3.4)

- **Sprawdzone (budowanie):** `dotnet build --no-restore` na `notatnik.csproj` po przeniesieniu `BuildPrependedMarkdown` do bloku `try` → `0` błędów, `0` ostrzeżeń.
- **Sprawdzone (zapis zgodny z opisem z rundy 4):** Uruchomienie 5 kolejnych zapisów notatek z polskimi znakami (`ąęćłńóśźż`) i myślnikiem `—` w tytule (`Notatka 1 — żółć` … `Notatka 5 — żółć`) → w pliku wynikowym dokładnie `5` nagłówków `##`, pierwszy wiersz to `## 2026-12-17 10:35 — Notatka 5 — żółć`, polskie znaki zachowane bez ucieczek (`UTF-8`).
- **Sprawdzone (obsługa błędu zapisu):** Próba zapisu do pliku z ustawionym atrybutem `ReadOnly` → przechwycony wyjątek `UnauthorizedAccessException` (zamiast zamknięcia aplikacji).
- **Nie wiadomo:** Jak zachowa się układ okna `MainWindow` przy bardzo szerokim oknie albo przy notatce o długości kilkudziesięciu tysięcy znaków, oraz co się stanie, gdy dwa uruchomione naraz okna notatnika zapiszą wpis w tej samej sekundzie.

## Sprawdzona nazwa z mojego kodu w dokumentacji

- **Nazwa z `MainWindow.axaml.cs`:** `new UTF8Encoding(false)` (konstruktor `UTF8Encoding(bool encoderShouldEmitUTF8Identifier)`)
- **Źródło:** [UTF8Encoding Constructors — Microsoft Learn (.NET 9)](https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.-ctor?view=net-9.0)
- **Data odczytania:** `2026-12-17`
- **Co robi:** Tworzy instancję kodowania UTF-8 z parametrem `encoderShouldEmitUTF8Identifier = false`, dzięki czemu `File.WriteAllText` zapisuje polskie znaki poprawnie w UTF-8, ale nie dopisuje na początku pliku znacznika kolejności bajtów (BOM — `EF BB BF`).
