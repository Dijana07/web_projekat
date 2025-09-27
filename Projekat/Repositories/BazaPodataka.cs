using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Projekat.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Projekat.Repositories
{
    public class BazaPodataka
    {
        public static List<Aranzman> Aranzmani { get; set; } = new List<Aranzman>();
        public static List<Aranzman> RezultatPretrageAranzmani { get; set; } = new List<Aranzman>();

        public static List<Smestaj> Smestaji { get; set; } = new List<Smestaj>();

        public static List<Smestaj> RezultatPretrageSmestaji { get; set; } = new List<Smestaj>();

        public static List<Korisnik> Korisnici { get; set; } = new List<Korisnik>();
        public static List<Korisnik> RezultatPretrageKorisnici { get; set; } = new List<Korisnik>();
        public static Korisnik UlogovaniKorisnik
        {
            get
            {
                if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Session["UlogovaniKorisnik"] != null)
                {
                    return (Korisnik)System.Web.HttpContext.Current.Session["UlogovaniKorisnik"];
                }
                return null;
            }
            set
            {
                System.Web.HttpContext.Current.Session["UlogovaniKorisnik"] = value;
            }
        }

        public static List<Rezervacija> RezultatPretrageRezervacije { get; set; } = new List<Rezervacija>();

        public static List<Komentar> Komentari { get; set; } = new List<Komentar>();

        public static void SacuvajKorisnike()
        {
            string path = HttpContext.Current.Server.MapPath("~/App_Data/korisnici.json");
            var settings = new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> { new StringEnumConverter() },
                DateFormatString = "dd/MM/yyyy"
            };
            string json = JsonConvert.SerializeObject(Korisnici, Formatting.Indented, settings);
            File.WriteAllText(path, json);
        }

        public static void SacuvajAranzmane()
        {
            string path = HttpContext.Current.Server.MapPath("~/App_Data/aranzmani.json");
            var settings = new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> { new StringEnumConverter() },
                DateFormatString = "dd/MM/yyyy"
            };
            string json = JsonConvert.SerializeObject(Aranzmani, Formatting.Indented, settings);
            File.WriteAllText(path, json);
        }

        public static void SacuvajKomentare()
        {
            string path = HttpContext.Current.Server.MapPath("~/App_Data/komentari.json");
            var settings = new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> { new StringEnumConverter() },
                DateFormatString = "dd/MM/yyyy"
            };
            string json = JsonConvert.SerializeObject(Komentari, Formatting.Indented, settings);
            File.WriteAllText(path, json);
        }

        public static List<Komentar> KomentariZaMenadzera()
        {
            var korisnik = UlogovaniKorisnik;
            var smestaji = korisnik.Aranzmani.SelectMany(a => a.Smestaji).ToList();

            List<Komentar> komentari = new List<Komentar>();
            foreach (var kom in Komentari)
            {
                if (smestaji.Any(a => a.Id == kom.Smestaj.Id))
                {
                    komentari.Add(kom);
                }
            }

            return komentari;
        }

        public static List<Rezervacija> RezervacijeZaMenadzera()
        {
            var korisnik = UlogovaniKorisnik;
            var aranzmaniMenadzera = korisnik.Aranzmani;

            var sveRezervacije = Korisnici.SelectMany(k => k.Rezervacije).ToList();
            var rezervacijeZaMenadzera = sveRezervacije.Where(r => aranzmaniMenadzera.Any(a =>
                a.Id == r.Aranzman.Id)).ToList();

            return rezervacijeZaMenadzera;
        }
    }
}