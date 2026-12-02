using SystemRezerwacji;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SystemRezerwacji
{
    public class SystemRezerwacji
    {
        private List<Wydarzenie> wydarzenia = new List<Wydarzenie>();

        public void DodajWydarzenie(Wydarzenie wydarzenie)
        {
            if (WyszukajWydarzenie(wydarzenie.Nazwa) != null)
            {
                Console.WriteLine("Wydarzenie o podanej nazwie już istnieje.");
                return;
            }

            wydarzenia.Add(wydarzenie);
            Console.WriteLine("Pomyślnie dodano wydarzenie.");
        }

        public void WyswietlWydarzenia()
        {
            if (wydarzenia.Count == 0)
            {
                Console.WriteLine("Brak zaplanowanych wydarzeń w systemie.");
                return;
            }

            Console.WriteLine("\n--- LISTA WYDARZEŃ ---");
            foreach (var wydarzenie in wydarzenia)
            {
                Console.WriteLine(wydarzenie.ToString());
            }
            Console.WriteLine("----------------------\n");
        }

        public Wydarzenie WyszukajWydarzenie(string nazwa)
        {
            return wydarzenia.FirstOrDefault(w => w.Nazwa.Equals(nazwa, StringComparison.OrdinalIgnoreCase));
        }

        public void ZapiszDoPliku(string sciezkaPliku)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(sciezkaPliku))
                {
                    foreach (var wydarzenie in wydarzenia)
                    {
                        writer.WriteLine(wydarzenie.DoFormatuPliku());
                    }
                }
                Console.WriteLine($"Dane zostały poprawnie zapisane do pliku: {sciezkaPliku}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Wystąpił błąd podczas zapisu do pliku: {ex.Message}");
            }
        }

        public void WczytajZPliku(string sciezkaPliku)
        {
            if (!File.Exists(sciezkaPliku))
            {
                Console.WriteLine("Plik z danymi nie istnieje.");
                return;
            }

            try
            {
                wydarzenia.Clear();
                string[] linie = File.ReadAllLines(sciezkaPliku);

                foreach (string linia in linie)
                {
                    if (string.IsNullOrWhiteSpace(linia)) continue;

                    string[] dane = linia.Split(';');
                    if (dane.Length == 4 &&
                        int.TryParse(dane[2], out int liczbaMiejsc) &&
                        int.TryParse(dane[3], out int zarezerwowaneMiejsca))
                    {
                        wydarzenia.Add(new Wydarzenie(dane[0], dane[1], liczbaMiejsc, zarezerwowaneMiejsca));
                    }
                }
                Console.WriteLine($"Pomyślnie wczytano {wydarzenia.Count} wydarzeń z pliku.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Wystąpił błąd podczas odczytu pliku: {ex.Message}");
            }
        }
    }
}