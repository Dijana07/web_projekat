using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Projekat.Models
{
    public class SmestajDTO
    {
        public string OriginalniNaziv { get; set; }
        public string Naziv { get; set; }
        public string TipSmestaja { get; set; }
        public int BrojZvezdica { get; set; }
        public bool Bazen { get; set; }
        public bool SpaCentar { get; set; }
        public bool WiFi { get; set; }
        public bool PrilagodjenoZaInv { get; set; }

        public SmestajDTO () { }
    }
}