using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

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
            smestaji = smestaji.Where(s => s.Obrisan == false).ToList();
            var smestaj = smestaji.First(a => a.Naziv == Request.Form["rezervacijaSmestaj"]);

            foreach (var jed in smestaj.ListaSmestJedinica.Where(sj => sj.Obrisana == false).ToList())
            {
                Guid idJed = new Guid(Request.Form["idJedinice"]);
                if (jed.IdJedinice == idJed)
                {
                    jed.Zauzeta = true;
                    Rezervacija rez = new Rezervacija(BazaPodataka.UlogovaniKorisnik.KorisnickoIme, Status.AKTIVNA, aranzman, jed);
                    BazaPodataka.UlogovaniKorisnik.Rezervacije.Add(rez);
                }
            }
            BazaPodataka.SacuvajKorisnike();
            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.RezultatPretrageSmestaji = smestaji;
            // treba da se prosledi i smestaj
            // pa onda isto kao gore da se izvuce smestaj pa onda smestajna jedinica i da se kod nju postavi zauzeto na true
            return RedirectToAction("Index", "Details", new { id = id });
        }

        public ActionResult LoginForm()
        {
            return View("Login", new { });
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
            BazaPodataka.RezultatPretrageRezervacije = BazaPodataka.UlogovaniKorisnik.Rezervacije;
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
            foreach (Korisnik k in BazaPodataka.Korisnici)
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

        // GET: User/FilterRezervacija
        public ActionResult FilterRezervacija(string NazivAranzmana, string SortiranjeRezervacija, string IdRez, string Status)
        {
            var rezervacije = BazaPodataka.UlogovaniKorisnik.Rezervacije;
            var rezultat = rezervacije.AsQueryable();

            if (!string.IsNullOrEmpty(NazivAranzmana))
                rezultat = rezultat.Where(a => a.Aranzman.Naziv.ToLower().Contains(NazivAranzmana.ToLower()));

            if (!string.IsNullOrEmpty(IdRez))
                rezultat = rezultat.Where(a => a.IDRezervacije.ToString().ToLower().Contains(IdRez.ToLower()));

            if (!string.IsNullOrEmpty(Status))
            {
                var st = (Status)Enum.Parse(typeof(Status), Status);
                rezultat = rezultat.Where(a => a.Status == st);
            }

            switch (SortiranjeRezervacija)
            {
                case "naziv_rastuce": rezultat = rezultat.OrderBy(a => a.Aranzman.Naziv); break;
                case "naziv_opadajuce": rezultat = rezultat.OrderByDescending(a => a.Aranzman.Naziv); break;
                default: rezultat = rezultat.OrderBy(a => a.Status); break;
            }

            BazaPodataka.RezultatPretrageRezervacije = rezultat.ToList();

            return View("Reservations");
        }

        [HttpPost]
        public ActionResult Cancel(string IdRezerv)
        {
            foreach (var r in BazaPodataka.UlogovaniKorisnik.Rezervacije)
            {
                if (r.IDRezervacije == (new Guid(IdRezerv)))
                {
                    r.Status = Status.OTKAZANA;
                    r.SmestajnaJedinica.Zauzeta = false;
                }
            }
            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();
            return View("Reservations");
        }

        public ActionResult Logout()
        {
            BazaPodataka.UlogovaniKorisnik = null;
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult AddComment(string TekstKomentara, string Ocena, string NazivSmestaja)
        {
            if (!string.IsNullOrEmpty(TekstKomentara) && !string.IsNullOrEmpty(Ocena))
            {
                string korIme = BazaPodataka.UlogovaniKorisnik.KorisnickoIme;
                Smestaj smestaj = new Smestaj();
                foreach (var s in BazaPodataka.Smestaji)
                {
                    if (s.Naziv == NazivSmestaja)
                    {
                        smestaj = s;
                    }
                }
                Komentar komentar = new Komentar(korIme, smestaj, TekstKomentara, Int32.Parse(Ocena), StatusKomentara.NEPREGLEDAN);
                BazaPodataka.Komentari.Add(komentar);
                BazaPodataka.SacuvajKomentare();
            }
            return View("Reservations");
        }

        public ActionResult AllUsers()
        {
            BazaPodataka.RezultatPretrageKorisnici = BazaPodataka.Korisnici;
            return View();
        }

        public ActionResult AllComments()
        {
            return View();
        }

        public ActionResult AllReservations()
        {
            return View();
        }

        // POST: User/FilterRezervacija
        public ActionResult FilterUsers(string Ime, string Prezime, string Uloga)
        {
            var korisnici = BazaPodataka.Korisnici;
            var rezultat = korisnici.AsQueryable();

            if (!string.IsNullOrEmpty(Ime))
                rezultat = rezultat.Where(a => a.Ime.ToLower().Contains(Ime.ToLower()));

            if (!string.IsNullOrEmpty(Prezime))
                rezultat = rezultat.Where(a => a.Prezime.ToLower().Contains(Prezime.ToLower()));

            if (!string.IsNullOrEmpty(Uloga))
            {
                var uloga = (Uloga)Enum.Parse(typeof(Uloga), Uloga);
                rezultat = rezultat.Where(a => a.Uloga == uloga);
            }


            BazaPodataka.RezultatPretrageKorisnici = rezultat.ToList();

            return View("AllUsers");
        }

        public ActionResult AddManagerForm()
        {
            return View("AddManager");
        }

        public ActionResult AddManager(string name, string surname, string email, DateTime dateOfBirth, string gender, string username, string password)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname)
                || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(gender)
                || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)
                || dateOfBirth == null)
            {
                ViewBag.regPoruka = "Svi podaci su obavezni!";
                return View();
            }
            if (username.Length < 5)
            {
                ViewBag.regPoruka = "Korisničko ime mora imati barem 5 karaktera!";
                return View();
            }
            if (password.Length < 5)
            {
                ViewBag.regPoruka = "Lozinka mora imati barem 5 karaktera!";
                return View();
            }
            foreach (Korisnik k in BazaPodataka.Korisnici)
            {
                if (k.KorisnickoIme == username)
                {
                    ViewBag.regPoruka = "Korisničko ime je zauzeto!";
                    return View();
                }
            }
            Korisnik noviKorisnik = new Korisnik(username, password, name, surname, gender, email, dateOfBirth, Uloga.MENADZER, new List<Rezervacija>(), new List<Aranzman>());
            BazaPodataka.Korisnici.Add(noviKorisnik);
            BazaPodataka.SacuvajKorisnike();
            return RedirectToAction("Index", "Home");
        }
    }
}