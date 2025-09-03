using Projekat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Projekat.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var korisnici = HttpContext.Application["Korisnici"] as List<Korisnik>;
            ViewBag.korisnici = korisnici ?? new List<Korisnik>();

            var aranzmani = HttpContext.Application["Aranzmani"] as List<Aranzman>;
            ViewBag.aranzmani = aranzmani ?? new List<Aranzman>();

            aranzmani = aranzmani.OrderBy(a => a.MinCena).ToList();
            var najboljaPonuda = aranzmani.Take(5).ToList();
            ViewBag.najboljaPonuda = najboljaPonuda ?? new List<Aranzman>();
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}