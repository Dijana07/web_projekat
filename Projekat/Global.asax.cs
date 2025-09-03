using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Projekat.Models;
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

            List<Korisnik> korisnici = UcitajKorisnike();
            HttpContext.Current.Application["Korisnici"] = korisnici;
            List<Aranzman> aranzmani = UcitajAranzmane();
            HttpContext.Current.Application["Aranzmani"] = aranzmani;
        }

        private List<T> CitanjeIzFajla<T>(string path)
        {
            if (!File.Exists(path))
                return new List<T>();

            string json = File.ReadAllText(path);

            return JsonConvert.DeserializeObject<List<T>>(json, settings) ?? new List<T>();
        }

        private List<Korisnik> UcitajKorisnike()
        {
            string usersPath = Server.MapPath("~/App_Data/korisnici.json");

            var korisnici = CitanjeIzFajla<Korisnik>(usersPath);

            return korisnici;
        }

        private List<Aranzman> UcitajAranzmane()
        {
            string aranzmaniPath = Server.MapPath("~/App_Data/aranzmani.json");
            var aranzmani = CitanjeIzFajla<Aranzman>(aranzmaniPath);
            return aranzmani;
        }
    }



}
