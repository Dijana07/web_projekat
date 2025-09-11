using Projekat.Models;
using Projekat.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Projekat.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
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