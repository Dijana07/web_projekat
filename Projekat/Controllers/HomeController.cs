using Projekat.Models;
using Projekat.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Projekat.Controllers
{
    // Kontroler koji je zaduzen za prikaz pocetne stranice
    // kao i stranice sa informacijama o agenciji, i kontaktu
    public class HomeController : Controller
    {
        
        // 'Najbolja' ponuda su u ovom slucaju najjeftiniji aranzmani
        // uzimaju se 5 najjeftinijih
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