# Margonem-lootlog (w trakcie)
Osobisty system do automatycznego śledzenia bić (*Kill Count*) oraz łupów w grze przeglądarkowej **Margonem**. Projekt łączy skrypt działający w przeglądarce z lokalnym backendem i bazą danych.

## Architektura projektu

System składa się z dwóch głównych modułów komunikujących się przez lokalne REST API (HTTP/JSON):

1. **Userscript (Tampermonkey / JavaScript):** działa w przeglądarce podczas gry, przechwytuje zakończenie walki oraz zdobyte przedmioty i wysyła dane na lokalny serwer.
2. **Backend i baza danych (C# / ASP.NET Core + EF Core + SQLite):** odbiera zdarzenia z gry, zapisuje je w bazie danych oraz udostępnia endpointy do filtrowania łupów (po przeciwniku, rzadkości) i zliczania liczby bić.

## Plan rozwoju (Roadmapa)

### Etap 1: Model danych i logika w konsoli (C#)
- [ ] Utworzenie projektu konsolowego w .NET
- [ ] Zdefiniowanie modelu `LootEntry` oraz typu wyliczeniowego `Rarity` (`Zwykly`, `Unikatowy`, `Heroiczny`, `Legendarny`)
- [ ] Implementacja zapisu w pamięci (`List<LootEntry>`), zliczania bić na przeciwnika oraz filtrowania łupów przy użyciu LINQ

### Etap 2: Web API (ASP.NET Core)
- [ ] Przeniesienie logiki do projektu ASP.NET Core Web API
- [ ] Utworzenie endpointu `POST /api/loots` do odbierania nowych wpisów
- [ ] Utworzenie endpointu `GET /api/loots` z obsługą filtrów (nazwa przeciwnika, rzadkość przedmiotu)
- [ ] Przetestowanie zapytań HTTP

### Etap 3: Baza danych (SQLite + Entity Framework Core)
- [ ] Konfiguracja bazy danych SQLite
- [ ] Utworzenie `DbContext` oraz pierwszej migracji bazy danych
- [ ] Zastąpienie tymczasowej listy w pamięci trwałym zapisem w bazie

### Etap 4: Integracja z grą (Tampermonkey)
- [ ] Stworzenie podstawowego skryptu w JS dla interfejsu gry
- [ ] Przechwytywanie nazwy pokonanego przeciwnika oraz nazwy i jakości łupu
- [ ] Wysyłanie danych z przeglądarki do lokalnego API (obsługa CORS / `GM_xmlhttpRequest`)

### Etap 5: Interfejs użytkownika (UI)
- [ ] Prosty panel do przeglądania statystyk i tabeli dropów
- [ ] Filtrowanie wyników po jakości i nazwie przeciwnika
- [ ] Wyświetlanie licznika bić (*KC*) oraz procentowej szansy na drop

## Uruchomienie projektu

Instrukcja uruchomienia i konfiguracji zostanie uzupełniona po ukończeniu Etapu 2 i 3.
