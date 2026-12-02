# System rezerwacji biletów

## Opis projektu
Aplikacja konsolowa napisana obiektowo w języku C#, umożliwiająca zarządzanie rezerwacjami biletów na wydarzenia. Program pozwala na dodawanie nowych wydarzeń, rezerwowanie oraz anulowanie biletów z pełną walidacją dostępności miejsc, wyświetlanie aktualnego stanu rezerwacji, a także zapis i odczyt danych z pliku tekstowego.

## Struktura projektu i opis klas
- **`Program.cs`** – główna klasa programu zawierająca menu konsolowe, pętlę główną oraz metody pomocnicze do obsługi interakcji z użytkownikiem i walidacji danych wejściowych.
- **`Wydarzenie.cs`** – klasa reprezentująca pojedyncze wydarzenie. 
  - *Najważniejsze metody:*
    - `ZarezerwujMiejsca(int ilosc)` – rezerwuje określoną liczbę miejsc, jeśli są dostępne (zwraca `true`/`false`).
    - `ZwolnijMiejsca(int ilosc)` – zwalnia (anuluje) określoną liczbę miejsc, jeśli rezerwacje istnieją.
    - `PobierzWolneMiejsca()` – zwraca liczbę wolnych miejsc.
    - `ToString()` – zwraca sformatowany tekst z informacjami o wydarzeniu.
- **`SystemRezerwacji.cs`** – klasa zarządzająca kolekcją (`List<Wydarzenie>`) oraz operacjami biznesowymi.
  - *Najważniejsze metody:*
    - `DodajWydarzenie(Wydarzenie wydarzenie)` – dodaje unikalne wydarzenie do listy.
    - `WyszukajWydarzenie(string nazwa)` – wyszukuje wydarzenie po nazwie (ignorując wielkość liter).
    - `ZapiszDoPliku(string sciezkaPliku)` – zapisuje stan wszystkich wydarzeń do pliku tekstowego.
    - `WczytajZPliku(string sciezkaPliku)` – wczytuje wydarzenia z pliku tekstowego.
- **`wydarzenia.txt`** – plik tekstowy przechowujący trwały stan danych w formacie rozdzielanym średnikami.

## Instrukcja uruchomienia programu

### Wymagania
- Zainstalowane środowisko **.NET SDK** (zalecana wersja 6.0 lub nowsza).

### Kompilacja i uruchomienie w konsoli
1. Sklonuj repozytorium i przejdź do katalogu projektu:
   ```bash
   git clone [https://github.com/sdrys231p2-coder/SystemRezerwacjiBiletow.git](https://github.com/sdrys231p2-coder/ZadanieBFilipiak.git)
   cd SystemRezerwacjiBiletow