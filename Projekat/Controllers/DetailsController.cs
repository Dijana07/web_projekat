using Projekat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Projekat.Controllers
{
    public class DetailsController : Controller
    {
        // GET: Details
        public ActionResult Index(int id)
        {
            var aranzmani = HttpContext.Application["Aranzmani"] as List<Aranzman> ?? new List<Aranzman>();
            var aranzman = aranzmani.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
                return HttpNotFound();

            return View("Details", aranzman);
        }
    }
}