# Margonem-lootlog
Osobisty system do automatycznego sledzenia bic (Kill Count) oraz lupow w grze przegladarkowej Margonem. Projekt laczy skrypt po stronie przegladarki z lokalnym backendem i baza danych.

## Architektura projektu

System sklada sie z dwoch glownych modulow komunikujacych sie przez lokalne REST API (HTTP/JSON):

1. **Userscript (Tampermonkey / JavaScript):** dziala w przegladarce podczas gry, przechwytuje zakonczenie walki oraz zdobyte przedmioty i wysyla dane na lokalny serwer.
2. **Backend & Baza danych (C# / ASP.NET Core + SQLite):** odbiera zdarzenia z gry, zapisuje je w bazie danych oraz udostepnia endpointy do filtrowania lupow (po mobie, rzadkosci) i zliczania ilosci bic.

## Plan rozwoju (Roadmapa)

### Etap 1: Model danych i logika w konsoli (C#)
- [ ] Utworzenie projektu konsolowego w .NET
- [ ] Zdefiniowanie modelu `LootEntry` oraz typu wyliczeniowego `Rarity` (Zwykly, Unikat, Heroik, Legenda)
- [ ] Implementacja zapisu w pamieci (`List<LootEntry>`), zliczania bic per mob oraz filtrowania lupow przy uzyciu LINQ

### Etap 2: Web API (ASP.NET Core)
- [ ] Przeniesienie logiki do projektu ASP.NET Core Web API
- [ ] Utworzenie endpointu `POST /api/loots` do odbierania nowych wpisow
- [ ] Utworzenie endpointu `GET /api/loots` z obsluga filtrow (nazwa moba, rzadkosc przedmiotu)
- [ ] Przetestowanie zapytan HTTP

### Etap 3: Baza danych (SQLite + Entity Framework Core)
- [ ] Konfiguracja bazy danych SQLite
- [ ] Utworzenie `DbContext` oraz pierwszej migracji bazy danych
- [ ] Zastapienie tymczasowej listy w pamieci trwalym zapisem w bazie

### Etap 4: Integracja z gra (Tampermonkey)
- [ ] Stworzenie podstawowego skryptu w JS dla interfejsu gry
- [ ] Przechwytywanie nazwy pokonanego przeciwnika oraz nazwy i jakosci lupu
- [ ] Wysylanie danych z przegladarki do lokalnego API (obsluga CORS / `GM_xmlhttpRequest`)

### Etap 5: Interfejs uzytkownika (UI)
- [ ] Prosty panel do przegladania statystyk i tabeli dropow
- [ ] Filtrowanie wynikow po jakosci (Zwykly / Unikat / Heroik / Legenda) i nazwie moba
- [ ] Wyswietlanie licznika bic (KC) oraz procentowej szansy na drop

## Wyzwania techniczne i rozwiazania

- **Problem:** 
  - **Rozwiazanie:** 

## Uruchomienie projektu
*(Instrukcja zostanie dodana po ukonczeniu Etapu 2 i 3)*