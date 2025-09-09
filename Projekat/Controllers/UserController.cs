using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Windows;

namespace Projekat.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {
            return View("User");
        }

        [HttpPost]
        public ActionResult Reserve(int id)
        {
            //TODO 
            /*
             provera da li je korisnik ulogovan
                ako nije onda return View("/Login")
             ako jeste onda se prikaze forma return View("/Details/Index") 
             potencijalno da Index (i druga) view prima bool VidljivaForma 
             preko koje ce da se renderuje

             */

            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            var aranzman = aranzmani.First(a => a.Id == id);
            var smestaji = aranzman.Smestaji;
            var smestaj = smestaji.First(a=> a.Naziv == Request.Form["rezervacijaSmestaj"]);

            foreach (var jed in smestaj.ListaSmestJedinica)
            {
                decimal cena = Decimal.Parse(Request.Form["rezervacijaCena"]);
                if (jed.Cena == cena)
                {
                    jed.Zauzeta = true;
                    Rezervacija rez = new Rezervacija(BazaPodataka.UlogovaniKorisnik.KorisnickoIme, Status.AKTIVNA, aranzman, jed);
                    BazaPodataka.UlogovaniKorisnik.Rezervacije.Add(rez);
                }
            }

            BazaPodataka.RezultatPretrageSmestaji = smestaji;
            // treba da se prosledi i smestaj
            // pa onda isto kao gore da se izvuce smestaj pa onda smestajna jedinica i da se kod nju postavi zauzeto na true
            return RedirectToAction("Index", "Details", new { id = aranzman.Id });
        }

        public ActionResult LoginForm()
        {
            return View("Login", new {});
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var korisnici = BazaPodataka.Korisnici;
            foreach (var k in korisnici)
            {
                if (k.KorisnickoIme == username && k.Lozinka == password)
                {
                    BazaPodataka.UlogovaniKorisnik = k;
                    ViewBag.poruka = "";
                    return RedirectToAction("Index", "Home");
                }
                if (k.KorisnickoIme == username)
                {
                    ViewBag.poruka = "Pogrešna lozinka!";
                    return View("Login");
                }
            }
            ViewBag.poruka = "Korisničko ime ne postoji!";
            return View("Login");
        }

        public ActionResult Reservations()
        {
            return View();
        }

        public ActionResult RegisterForm()
        {
            return View("Registration");
        }

        public ActionResult Register(string name, string surname, string email, DateTime dateOfBirth, string gender, string username, string password)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname)
                || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(gender) 
                || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) 
                || dateOfBirth == null)
            {
                ViewBag.regPoruka = "Svi podaci su obavezni!";
                return View("Registration");
            }
            if (username.Length < 5)
            {
                ViewBag.regPoruka = "Korisničko ime mora imati barem 5 karaktera!";
                return View("Registration");
            }
            if (password.Length < 5)
            {
                ViewBag.regPoruka = "Lozinka mora imati barem 5 karaktera!";
                return View("Registration");
            }
            foreach(Korisnik k in BazaPodataka.Korisnici)
            {
                if (k.KorisnickoIme == username)
                {
                    ViewBag.regPoruka = "Korisničko ime je zauzeto!";
                    return View("Registration");
                }
            }
            Korisnik noviKorisnik = new Korisnik(username, password, name, surname, gender, email, dateOfBirth, Uloga.TURISTA, new List<Rezervacija>(), new List<Aranzman>());
            BazaPodataka.Korisnici.Add(noviKorisnik);
            BazaPodataka.UlogovaniKorisnik = noviKorisnik;
            BazaPodataka.SacuvajKorisnike();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult EditUser(string name, string surname, string email, DateTime dateOfBirth, string gender, string username, string password, string newPassword)
        {
            Korisnik korisnik = BazaPodataka.UlogovaniKorisnik;
            if (username.Length < 5)
            {
                ViewBag.regPoruka = "Korisničko ime mora imati barem 5 karaktera!";
                return View("User");
            }
            if (password.Length < 5)
            {
                ViewBag.regPoruka = "Lozinka mora imati barem 5 karaktera!";
                return View("User");
            }
            foreach (Korisnik k in BazaPodataka.Korisnici)
            {
                if (k.Equals(korisnik))
                {
                    continue;
                }
                if (k.KorisnickoIme == username)
                {
                    ViewBag.regPoruka = "Korisničko ime je zauzeto!";
                    return View("User");
                }
            }
            if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(newPassword))
            {
                if (password == korisnik.Lozinka)
                    korisnik.Lozinka = newPassword;
            }

            korisnik.KorisnickoIme = username;
            korisnik.Ime = name;
            korisnik.Prezime = surname;
            korisnik.Email = email;
            korisnik.DatumRodjenja = dateOfBirth;
            korisnik.Pol = gender;
            korisnik.Email = email;
            BazaPodataka.SacuvajKorisnike();
            return View("User");
        }
    }
}