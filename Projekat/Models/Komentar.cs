using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Projekat.Models
{
    public class Komentar
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Korisnicko ime turiste nije dobro uneto.")]
        public string IDTuriste {  get; set; }

        public Smestaj Smestaj { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Tekst komentara nije dobro unet.")]
        public string Tekst { get; set; }

        [Required(ErrorMessage = "Ocena smestaja nije dobro uneta.")]
        public int? Ocena { get; set; }

        public Komentar(string iDTuriste, Smestaj smestaj, string tekst, int ocena)
        {
            IDTuriste = iDTuriste;
            Smestaj = smestaj;
            Tekst = tekst;
            Ocena = ocena;
        }
    }
}