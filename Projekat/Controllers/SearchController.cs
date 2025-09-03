using Projekat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Projekat.Controllers
{
    public class SearchController : Controller
    {
        // GET: Search
        public ActionResult Index()
        {
            var aranzmani = HttpContext.Application["Aranzmani"] as List<Aranzman>;
            ViewBag.aranzmani = aranzmani ?? new List<Aranzman>();

            return View("Search");
        }
    }
}