using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Projekat.Models
{
    public class SmestajnaJedinica
    {
        [Required(ErrorMessage = "Broj gostiju nije dobro unet.")]
        public int? BrojGostiju { get; set; }
        public bool KucniLjubimci { get; set; }

        [Required(ErrorMessage = "Cena nije dobro uneta.")]
        public double? Cena { get; set; }

        public bool Obrisana { get; set; }

        public SmestajnaJedinica(int brojGostiju, bool kucniLjubimci, double cena, bool obrisana)
        {
            BrojGostiju = brojGostiju;
            KucniLjubimci = kucniLjubimci;
            Cena = cena;
            Obrisana = obrisana;
        }

        public SmestajnaJedinica() { }
    }
}