using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Projekat
{
    public class MvcApplication : System.Web.HttpApplication
    {
        JsonSerializerSettings settings = new JsonSerializerSettings();

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

			settings.Converters = new List<JsonConverter> { new StringEnumConverter() };
            settings.DateFormatString = "dd/MM/yyyy";
            settings.DateParseHandling = DateParseHandling.DateTime;

            UcitajPodatke();
        }

        private List<T> CitanjeIzFajla<T>(string path)
        {
            if (!File.Exists(path))
                return new List<T>();

            string json = File.ReadAllText(path);

            return JsonConvert.DeserializeObject<List<T>>(json, settings) ?? new List<T>();
        }

        private void UcitajPodatke()
        {
            string korisniciPath = Server.MapPath("~/App_Data/korisnici.json");
            BazaPodataka.Korisnici = CitanjeIzFajla<Korisnik>(korisniciPath);
            if (BazaPodataka.Korisnici == null)
            {
                BazaPodataka.Korisnici = new List<Korisnik>();
            }

            string aranzmaniPath = Server.MapPath("~/App_Data/aranzmani.json");
            BazaPodataka.Aranzmani = CitanjeIzFajla<Aranzman>(aranzmaniPath);
            if (BazaPodataka.Aranzmani == null)
            {
                BazaPodataka.Aranzmani = new List<Aranzman>();
                BazaPodataka.Smestaji = new List<Smestaj>();
            }
            else
            {
                foreach (Aranzman a in BazaPodataka.Aranzmani)
                {
                    BazaPodataka.Smestaji.AddRange(a.Smestaji);
                }
            }

            string komentariPath = Server.MapPath("~/App_Data/komentari.json");
            BazaPodataka.Komentari = CitanjeIzFajla<Komentar>(komentariPath);
            if (BazaPodataka.Komentari == null)
            {
                BazaPodataka.Komentari = new List<Komentar>();
            }
        }
    }
}
