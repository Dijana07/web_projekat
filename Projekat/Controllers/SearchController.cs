using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Projekat.Controllers
{
    // Kontroler koji je zaduzen za filtriranje svih aranzmana u sistemu
    public class SearchController : Controller
    {
        // Prikazuje sve aranzmane
        public ActionResult Index()
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            BazaPodataka.RezultatPretrageAranzmani = aranzmani;
            return View("Search");
        }

        // Filtrira i sortira aranzmane 
        public ActionResult Filter(DateTime? DatumPocetkaMin, DateTime? DatumPocetkaMax,
            DateTime? DatumZavrsetkaMin, DateTime? DatumZavrsetkaMax,
            string TipPrevoza, string TipAranzmana, string Naziv, string Sortiranje)
        {
            var aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            var rezultat = aranzmani.AsQueryable();

            if (DatumPocetkaMin.HasValue)
                rezultat = rezultat.Where(a => a.DatumPocetka >= DatumPocetkaMin.Value);

            if (DatumPocetkaMax.HasValue)
                rezultat = rezultat.Where(a => a.DatumPocetka <= DatumPocetkaMax.Value);

            if (DatumZavrsetkaMin.HasValue)
                rezultat = rezultat.Where(a => a.DatumZavrsetka >= DatumZavrsetkaMin.Value);

            if (DatumZavrsetkaMax.HasValue)
                rezultat = rezultat.Where(a => a.DatumZavrsetka <= DatumZavrsetkaMax.Value);

            if (!string.IsNullOrEmpty(TipPrevoza))
            {
                var tp = (TipPrevoza)Enum.Parse(typeof(TipPrevoza), TipPrevoza);
                rezultat = rezultat.Where(a => a.TipPrevoza == tp);
            }

            if (!string.IsNullOrEmpty(TipAranzmana))
            {
                var ta = (TipAranzmana)Enum.Parse(typeof(TipAranzmana), TipAranzmana);
                rezultat = rezultat.Where(a => a.TipAranzmana == ta);
            }

            if (!string.IsNullOrEmpty(Naziv))
                rezultat = rezultat.Where(a => a.Naziv.ToLower().Contains(Naziv.ToLower()));

            switch (Sortiranje)
            {
                case "naziv_rastuce": rezultat = rezultat.OrderBy(a => a.Lokacija); break;
                case "naziv_opadajuce": rezultat = rezultat.OrderByDescending(a => a.Lokacija); break;
                case "pocetak_rastuce": rezultat = rezultat.OrderBy(a => a.DatumPocetka); break;
                case "pocetak_opadajuce": rezultat = rezultat.OrderByDescending(a => a.DatumPocetka); break;
                case "zavrsetak_rastuce": rezultat = rezultat.OrderBy(a => a.DatumZavrsetka); break;
                case "zavrsetak_opadajuce": rezultat = rezultat.OrderByDescending(a => a.DatumZavrsetka); break;
                default: rezultat = rezultat.OrderBy(a => a.MinCena); break;
            }

            BazaPodataka.RezultatPretrageAranzmani = rezultat.ToList();

            return View("Search");
        }
    }
}