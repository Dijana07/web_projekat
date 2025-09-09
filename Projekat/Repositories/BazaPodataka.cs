using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using Projekat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;

namespace Projekat.Repositories
{
    public class BazaPodataka
    {
        public static List<Aranzman> Aranzmani { get; set; } = new List<Aranzman>();
        public static List<Aranzman> RezultatPretrageAranzmani { get; set; } = new List<Aranzman>();

        public static List<Smestaj> Smestaji { get; set; } = new List<Smestaj>();

        public static List<Smestaj> RezultatPretrageSmestaji { get; set; } = new List<Smestaj>();

        public static List<Korisnik> Korisnici { get; set; } = new List<Korisnik>();
        public static Korisnik UlogovaniKorisnik { get; set; }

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
    }
}