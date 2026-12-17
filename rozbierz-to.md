# Rozbierz to — analiza fragmentu `NotesWindow.axaml.cs` (Zadanie 3.4)

Pierwszy błąd z fragmentu z lekcji 3d (`new SaveFileDialog()`, klasa usunięta w Avalonia 12 — kształt: *coś, czego nie ma*, ujawnia się przy budowaniu) został omówiony w treści lekcji. Poniżej rozebrane są **trzy pozostałe błędy** z tego fragmentu wraz ze sprawdzeniem mojego notatnika (`MainWindow.axaml.cs`).

---

## Błąd 1: `System.Timers.Timer` zmieniający kontrolkę `StatusText.Text` spoza wątku interfejsu

- **Na czym polega:** Zdarzenie `autosaveTimer.Elapsed` klasy `System.Timers.Timer` wykonuje się w wątku puli roboczej (w tle), a nie w wątku interfejsu użytkownika (UI thread). Bezpośrednie przypisanie `StatusText.Text = "Zapisano"` spoza wątku UI kończy się w Avalonii wyjątkiem `InvalidOperationException: Call from invalid thread` (ponadto ten timer w ogóle niczego nie zapisuje na dysk — ustawia jedynie napis `"Zapisano"`).
- **Kształt halucynacji:** **Coś, co istnieje, użyte źle** (istniejąca klasa .NET `System.Timers.Timer` użyta zamiast `Avalonia.Threading.DispatcherTimer`).
- **Kiedy się ujawni:** **Przy uruchomieniu / w trakcie działania** — kompilacja przechodzi bez błędów, a aplikacja wywala się po 60 sekundach przy pierwszym wywołaniu `Elapsed`.
- **Czym to sprawdzić:** Uruchomić program i poczekać 60 sekund (lub na chwilę skrócić interwał do `1000` ms) oraz zajrzeć do dokumentacji wątkowania Avalonii ([Avalonia Docs — Threading](https://docs.avaloniaui.net/docs/app-development/threading)).
- **Mój notatnik:** Mój notatnik nie ma tego błędu — sprawdziłem wyszukiwaniem w `MainWindow.axaml.cs`, że w ogóle nie korzysta z `System.Timers.Timer` ani wątków w tle, a `StatusText.Text` jest ustawiane wyłącznie w metodach zdarzeń UI (`OnSaveClick` i `OnNoteSelectionChanged`).

---

## Błąd 2: `File.WriteAllText(path, NoteBox.Text)` nadpisuje cały plik i kasuje wcześniejsze notatki

- **Na czym polega:** Wywołanie `File.WriteAllText(path, NoteBox.Text)` za każdym razem zastępuje całą zawartość pliku wyłącznie bieżącą treścią pola `NoteBox`, bez wcześniejszego wczytania starych wpisów, bez nagłówka `## RRRR-MM-DD GG:MM — Tytuł` i bez wstawiania nowej notatki na górze; dodatkowo brak sprawdzenia, czy `path` nie jest puste/`null` po anulowaniu okna dialogowego.
- **Kształt halucynacji:** **Coś, co istnieje, użyte źle** (poprawna metoda standardowej biblioteki `File.WriteAllText` użyta tak, że działa bez błędu, ale po cichu niszczy poprzednie wpisy zamiast je zachowywać).
- **Kiedy się ujawni:** **Dopiero po kilku zapisach** — po pierwszym zapisie plik wygląda poprawnie, a utrata danych wychodzi dopiero po zapisaniu drugiej i kolejnych notatek oraz otwarciu pliku w edytorze tekstu.
- **Czym to sprawdzić:** Zapisać kolejno 5 różnych notatek i otworzyć plik `notatki.md` w edytorze tekstu, licząc liczbę wpisów i sprawdzając ich kolejność.
- **Mój notatnik:** Mój notatnik nie ma tego błędu — sprawdziłem zarówno w kodzie `BuildPrependedMarkdown` (najpierw czyta cały istniejący `notatki.md` przez `File.ReadAllText`, a potem dopisuje nową notatkę na górze), jak i uruchomieniem testu 5 kolejnych zapisów z polskimi znakami, po którym plik zawierał wszystkie 5 nagłówków `##` z najnowszym wpisem na górze.

---

## Błąd 3: Fałszywy komentarz `// Obsługa błędów zapisu jest w środku.`

- **Na czym polega:** Komentarz nad metodą `SaveButton_Click` zapewnia, że obsługa błędów zapisu znajduje się w środku metody, ale w jej ciele nie ma ani bloku `try` / `catch`, ani sprawdzenia wartości `path` — przy błędzie dostępu do pliku lub anulowaniu okna aplikacja kończy się nieobsłużonym wyjątkiem.
- **Kształt halucynacji:** **Zdanie o kodzie, które nie jest prawdą** (twierdzenie w komentarzu sprzeczne z faktycznym kodem, którego kompilator nie ma jak wychwycić).
- **Kiedy się ujawni:** **Przy czytaniu kodu albo przy uruchomieniu w sytuacji błędu I/O** (np. gdy plik docelowy jest tylko do odczytu lub użytkownik kliknie „Anuluj”).
- **Czym to sprawdzić:** Przeczytać ciało metody `SaveButton_Click` linijka po linijce oraz przetestować zapis, gdy plik `notatki.md` ma ustawiony atrybut „tylko do odczytu”.
- **Mój notatnik:** W moim notatniku `File.WriteAllText` było już w bloku `try` / `catch (Exception ex)` z komunikatem w `StatusText`, ale podczas sprawdzania `MainWindow.axaml.cs` znalazłem pokrewny błąd: wywołanie `BuildPrependedMarkdown` (czytające istniejący `notatki.md` przez `File.ReadAllText`) stało jeszcze przed blokiem `try`, więc przeniosłem je do środka `try` w osobnym commicie i potwierdziłem przechwycenie `UnauthorizedAccessException` na pliku tylko do odczytu.
