public enum StatusKomentara { ODOBREN, ODBIJEN, NEPREGLEDAN }

namespace Projekat.Models
{
    public class Komentar
    {
        public string IDTuriste { get; set; }

        public Smestaj Smestaj { get; set; }

        public string Tekst { get; set; }

        public int Ocena { get; set; }

        public StatusKomentara StatusKomentara { get; set; }

        public Komentar(string iDTuriste, Smestaj smestaj, string tekst, int ocena, StatusKomentara status)
        {
            IDTuriste = iDTuriste;
            Smestaj = smestaj;
            Tekst = tekst;
            Ocena = ocena;
            StatusKomentara = status;
        }
    }
}