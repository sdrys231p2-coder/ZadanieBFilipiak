using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacji
{
    public class Wydarzenie
    {
        public string Nazwa { get; private set; }
        public string Data { get; private set; }
        public int LiczbaMiejsc { get; private set; }
        public int ZarezerwowaneMiejsca { get; private set; }

        public Wydarzenie(string nazwa, string data, int liczbaMiejsc, int zarezerwowaneMiejsca = 0)
        {
            Nazwa = nazwa;
            Data = data;
            LiczbaMiejsc = liczbaMiejsc;
            ZarezerwowaneMiejsca = zarezerwowaneMiejsca;
        }

        public int PobierzWolneMiejsca()
        {
            return LiczbaMiejsc - ZarezerwowaneMiejsca;
        }

        public bool ZarezerwujMiejsca(int ilosc)
        {
            if (ilosc <= 0)
            {
                Console.WriteLine("Liczba miejsc musi być większa od zera.");
                return false;
            }

            if (ilosc > PobierzWolneMiejsca())
            {
                Console.WriteLine("Brak wystarczającej liczby miejsc");
                return false;
            }

            ZarezerwowaneMiejsca += ilosc;
            return true;
        }

        public bool ZwolnijMiejsca(int ilosc)
        {
            if (ilosc <= 0)
            {
                Console.WriteLine("Liczba miejsc do anulowania musi być większa od zera.");
                return false;
            }

            if (ilosc > ZarezerwowaneMiejsca)
            {
                Console.WriteLine("Nie można anulować więcej miejsc niż zarezerwowano");
                return false;
            }

            ZarezerwowaneMiejsca -= ilosc;
            return true;
        }

        public override string ToString()
        {
            return $"Wydarzenie: {Nazwa} | Data: {Data} | Miejsca: {ZarezerwowaneMiejsca}/{LiczbaMiejsc} (Wolne: {PobierzWolneMiejsca()})";
        }

        public string DoFormatuPliku()
        {
            return $"{Nazwa};{Data};{LiczbaMiejsc};{ZarezerwowaneMiejsca}";
        }
    }
}
