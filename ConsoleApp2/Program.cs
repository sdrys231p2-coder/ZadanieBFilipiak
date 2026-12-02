using SystemRezerwacji;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacji
{
    class Program
    {
        static void Main(string[] args)
        {
            SystemRezerwacji system = new SystemRezerwacji();
            string domyslnyPlik = "wydarzenia.txt";
            bool dziala = true;

            while (dziala)
            {
                Console.WriteLine("\n=== SYSTEM REZERWACJI BILETÓW ===");
                Console.WriteLine("1. Dodaj wydarzenie");
                Console.WriteLine("2. Wyświetl listę wydarzeń");
                Console.WriteLine("3. Zarezerwuj bilety");
                Console.WriteLine("4. Anuluj rezerwację");
                Console.WriteLine("5. Zapisz dane do pliku");
                Console.WriteLine("6. Wczytaj dane z pliku");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybierz opcję: ");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        ObsluzDodawanieWydarzenia(system);
                        break;
                    case "2":
                        system.WyswietlWydarzenia();
                        break;
                    case "3":
                        ObsluzRezerwacje(system);
                        break;
                    case "4":
                        ObsluzAnulowanie(system);
                        break;
                    case "5":
                        system.ZapiszDoPliku(domyslnyPlik);
                        break;
                    case "6":
                        system.WczytajZPliku(domyslnyPlik);
                        break;
                    case "0":
                        dziala = false;
                        Console.WriteLine("Zamykanie programu...");
                        break;
                    default:
                        Console.WriteLine("Nieprawidłowa opcja. Spróbuj ponownie.");
                        break;
                }
            }
        }

        static void ObsluzDodawanieWydarzenia(SystemRezerwacji system)
        {
            Console.Write("Podaj nazwę wydarzenia: ");
            string nazwa = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nazwa))
            {
                Console.WriteLine("Nazwa nie może być pusta.");
                return;
            }

            Console.Write("Podaj datę wydarzenia (np. 2026-12-15): ");
            string data = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(data))
            {
                Console.WriteLine("Data nie może być pusta.");
                return;
            }

            Console.Write("Podaj całkowitą liczbę miejsc: ");
            if (!int.TryParse(Console.ReadLine(), out int liczbaMiejsc) || liczbaMiejsc <= 0)
            {
                Console.WriteLine("Podano nieprawidłową liczbę miejsc.");
                return;
            }

            Wydarzenie noweWydarzenie = new Wydarzenie(nazwa, data, liczbaMiejsc);
            system.DodajWydarzenie(noweWydarzenie);
        }

        static void ObsluzRezerwacje(SystemRezerwacji system)
        {
            Console.Write("Podaj nazwę wydarzenia: ");
            string nazwa = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nazwa)) return;

            Wydarzenie wydarzenie = system.WyszukajWydarzenie(nazwa);
            if (wydarzenie == null)
            {
                Console.WriteLine("Nie znaleziono wydarzenia o podanej nazwie.");
                return;
            }

            Console.Write($"Podaj liczbę biletów do rezerwacji (wolne: {wydarzenie.PobierzWolneMiejsca()}): ");
            if (!int.TryParse(Console.ReadLine(), out int ilosc))
            {
                Console.WriteLine("Nieprawidłowa wartość liczbowa.");
                return;
            }

            if (wydarzenie.ZarezerwujMiejsca(ilosc))
            {
                Console.WriteLine($"Zarezerwowano {ilosc} miejsc(a) na wydarzenie \"{wydarzenie.Nazwa}\".");
            }
        }

        static void ObsluzAnulowanie(SystemRezerwacji system)
        {
            Console.Write("Podaj nazwę wydarzenia: ");
            string nazwa = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nazwa)) return;

            Wydarzenie wydarzenie = system.WyszukajWydarzenie(nazwa);
            if (wydarzenie == null)
            {
                Console.WriteLine("Nie znaleziono wydarzenia o podanej nazwie.");
                return;
            }

            Console.Write($"Podaj liczbę biletów do anulowania (zarezerwowane: {wydarzenie.ZarezerwowaneMiejsca}): ");
            if (!int.TryParse(Console.ReadLine(), out int ilosc))
            {
                Console.WriteLine("Nieprawidłowa wartość liczbowa.");
                return;
            }

            if (wydarzenie.ZwolnijMiejsca(ilosc))
            {
                Console.WriteLine($"Anulowano rezerwację {ilosc} miejsc(a) na wydarzenie \"{wydarzenie.Nazwa}\".");
            }
        }
    }
}