using Projekat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Projekat.Repositories
{
    public class BazaPodataka
    {
        public static List<Aranzman> Aranzmani { get; set; } = new List<Aranzman>();
        public static List<Korisnik> Korisnici { get; set; } = new List<Korisnik>();

        public static List<Aranzman> RezultatPretrageAranzmani { get; set; } = new List<Aranzman>();

        public static List<Smestaj> Smestaji { get; set; } = new List<Smestaj>();

        public static List<Smestaj> RezultatPretrageSmestaji { get; set; } = new List<Smestaj>();
    }
}