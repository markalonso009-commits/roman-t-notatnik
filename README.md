# Notatnik (Moduł 3b — Zadanie 3.2)

Aplikacja desktopowa w **Avalonia UI** (`.NET 9.0`), zbudowana w ramach lekcji **3b — Budowa 2: jak prosić, żeby dostać**. Zapisuje notatki w kodowaniu UTF-8 do pliku `notatki.md` w folderze projektu według docelowego formatu z rundy 4 (najnowsza notatka na górze, polskie znaki zachowane, pusta linia między wpisami, brak utraty wpisów po piątym i kolejnych zapisach) oraz zawiera obsługę błędu zapisu dopisaną własną ręką (`try` / `catch` z komunikatem w `StatusText`).

---

## Zawartość katalogu `rundy/`

- `rundy/runda-1.md` — wynik jednozdaniowej prośby bez podanego formatu (model sam wybrał tablicę JSON w `notes.json`, domyślne ucieczki Unicode dla polskich znaków typu `\u0105` oraz dopisywanie nowych notatek na końcu).
- `rundy/runda-1-powtorka.md` — powtórne uruchomienie tej samej prośby z rundy 1 bez zmiany ani jednego znaku.
- `rundy/runda-2.md` — prośba uzupełniona o słowny opis formatu (`notatki.md`, UTF-8, najnowsza na górze), w której opis słowny zostawił drobne pola do interpretacji (sekundy w godzinie, zwykły łącznik `-` zamiast myślnika `—` oraz podwójna pusta linia).
- `rundy/runda-3.md` — prośba z jednym przykładem (*one-shot*), która ustaliła dokładny nagłówek `## RRRR-MM-DD GG:MM — Tytuł` i pojedynczą pustą linię, ale opierała się na prostych tytułach bez myślnika w treści tytułu.
- `rundy/runda-4.md` — prośba z trzema zróżnicowanymi przykładami (*few-shot*: wpis jednolinijkowy, wielolinijkowy oraz z polskimi znakami i myślnikiem `—` w tytule) sprawdzona na pięciu kolejnych zapisach.
- `rundy/runda-5.md` — wynik prośby wygenerowanej przez model za pomocą *meta-promptu* (model dopisał niezamawiane metadane: skrócone `ID`, pełny znacznik sekund, licznik znaków oraz linie poziome `---`).

---

## Powtórka rundy 1 (`rundy/runda-1-powtorka.md`) a niedeterminizm

### Co różni `runda-1.md` od `runda-1-powtorka.md`?

Przy identycznej, jednozdaniowej prośbie z rundy 1:
- w pierwszym podejściu (`runda-1.md`) powstał plik **JSON** (`notes.json`) z polami `"title"`, `"content"`, `"createdAt"` w formacie ISO-8601 oraz z polskimi znakami zamienionymi przez domyślny serializator na sekwencje `\u0105`, `\u00F3`, `\u017C`;
- w powtórce (`runda-1-powtorka.md`) powstał zwykły **plik tekstowy** (`notes.txt`), w którym polskie znaki zostały zapisane wprost w UTF-8, data ma postać `[dd.MM.yyyy HH:mm]`, a poszczególne wpisy są rozdzielone linią myślników `------------------------` (nadal jednak dopisywane na końcu pliku).

### Ile z różnicy między rundami 1–4 mogło wziąć się z tego samego zjawiska?

Niedeterminizm modelu odpowiada głównie za losowy wybór tych cech wyniku, których prośba w ogóle nie narzuciła (takich jak JSON kontra zwykły tekst w rundzie 1 albo liczba pustych linii i sekundy w rundzie 2), natomiast stopniowe przejście w rundach 2–4 do dokładnego układu `## RRRR-MM-DD GG:MM — Tytuł` z najnowszą notatką na górze wynika już bezpośrednio z dopisania formatu i zróżnicowanych przykładów, a nie z przypadku.

---

## Rada ze strony producenta modelu (spoza lekcji)

- **Model / producent:** **Gemini 4 Carbon** (Google)
- **Rada:** **Rozbijanie złożonej prośby na osobne, pojedyncze składowe (*Break down prompts into components — Break down instructions*)** — zamiast łączyć wiele niezależnych zachowań w jednej rozbudowanej instrukcji, wydzielać po jednej instrukcji na jedno konkretne zadanie w kolejnych krokach.
- **Źródło:** [Prompt design strategies — Break down prompts into components (Google Gemini API Docs)](https://ai.google.dev/gemini-api/docs/prompting-strategies#prompt-components)
- **Data odczytania:** `2026-12-10`
- **Co zrobiła z notatnikiem:** Wydzielenie obsługi kliknięcia pozycji na liście zapisanych notatek do osobnej, jednozadaniowej prośby pozwoliło dodać wczytywanie tytułu i pełnej treści wybranej notatki do pól okna bez naruszenia wypracowanego w rundzie 4 formatu zapisu w `notatki.md` ani ręcznej obsługi błędów `try` / `catch`.

---

## Uruchomienie

```powershell
dotnet run
```
