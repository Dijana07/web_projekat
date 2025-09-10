using Newtonsoft.Json;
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
        public decimal? Cena { get; set; }

        public bool Obrisana { get; set; }

        public bool Zauzeta { get; set; }

        public Guid IdJedinice { get; set; }

        public SmestajnaJedinica(int brojGostiju, bool kucniLjubimci, decimal cena, bool obrisana, bool zauzeta, Guid idJedinice)
        {
            BrojGostiju = brojGostiju;
            KucniLjubimci = kucniLjubimci;
            Cena = cena;
            Obrisana = obrisana;
            Zauzeta = zauzeta;
            IdJedinice = idJedinice;
        }

        public SmestajnaJedinica() { }
    }
}