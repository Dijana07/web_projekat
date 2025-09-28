using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Mvc;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;
using RouteAttribute = System.Web.Http.RouteAttribute;

namespace Projekat.Controllers
{
    // Kontroler koji je zaduzen za sve akcije vezane za korisnika
    // rezervacija, izmena profila, prijava, registracija, dodavanje novog menadzera (od strane admina)...
    // kada kod se napravi neka izmena, azuriraju se dve kolekcije u 'bazi'
    // Aranzmani su svi aranzmani u sistemu, svih menadzera, i sa SacuvajAranzmane() se cuvaju promene u aranzmani.json fajlu
    // SacuvajKorisnike() se koristi da bi se sacuvale promene i za trenutno prijavljenog korisnika, kako bi bile odmah vidljive i
    // promene se cuvaju u korisnici.json fajlu
    public class UserController : Controller
    {
        #region GET metode

        // Prikazuje stranicu sa podacima za korisnika
        public ActionResult Index()
        {
            return View("User");
        }

        // Prikauje stranicu za prijavljivanje, ako je korisnik vec prijavljen, preusmerava na pocetnu stranicu
        public ActionResult LoginForm(string returnUrl)
        {
            if (BazaPodataka.UlogovaniKorisnik != null)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View("Login", new { });
        }

        // Prikazuje rezervacije za korisnika, ako je prijavljen
        public ActionResult Reservations()
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }

            BazaPodataka.RezultatPretrageRezervacije = BazaPodataka.UlogovaniKorisnik.Rezervacije;
            return View();
        }

        // Prikazuje stranicu za registraciju, ako je korisnik vec prijavljen, preusmerava ga na pocetnu stranicu
        public ActionResult RegisterForm(string returnUrl)
        {
            if (BazaPodataka.UlogovaniKorisnik != null)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View("Registration");
        }

        // Metoda za pretragu rezervacija
        public ActionResult FilterRezervacija(string NazivAranzmana, string SortiranjeRezervacija, string IdRez, string Status)
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }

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

        // MEtoda za odjavljivanje
        public ActionResult Logout()
        {
            BazaPodataka.UlogovaniKorisnik = null;
            return RedirectToAction("Index", "Home");
        }

        // Metoda koja prikazuje stranicu za pregled svih korisnika u sistemu
        public ActionResult AllUsers()
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }
            if (BazaPodataka.UlogovaniKorisnik.Uloga != Uloga.ADMIN)
            {
                ViewBag.AccessError = "Morate biti administrator da biste pristupili ovoj stranici.";
                return View("Error");
            }
            BazaPodataka.RezultatPretrageKorisnici = BazaPodataka.Korisnici;
            return View();
        }

        // Metoda koja prikazuje stranicu za pregled svih komentara za prijavljenog menadzera
        public ActionResult AllComments()
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }
            if (BazaPodataka.UlogovaniKorisnik.Uloga != Uloga.MENADZER)
            {
                ViewBag.AccessError = "Morate biti menadžer da biste pristupili ovoj stranici.";
                return View("Error");
            }
            return View();
        }

        // Metoda koja prikazuje stranicu za pregled svih rezervacija za prijavljenog menadzera
        public ActionResult AllReservations()
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }
            if (BazaPodataka.UlogovaniKorisnik.Uloga != Uloga.MENADZER)
            {
                ViewBag.AccessError = "Morate biti menadžer da biste pristupili ovoj stranici.";
                return View("Error");
            }
            return View();
        }

        // Metoda za pretragu korisnika na stranici za prikaz svih korisnika
        public ActionResult FilterUsers(string Ime, string Prezime, string Uloga)
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }
            if (BazaPodataka.UlogovaniKorisnik.Uloga != global::Uloga.ADMIN)
            {
                ViewBag.AccessError = "Morate biti administrator da biste pristupili ovoj stranici.";
                return View("Error");
            }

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

        // Prikazuje stranicu za dodavanje novog menadzera od strane administratora
        public ActionResult AddManagerForm()
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }
            if (BazaPodataka.UlogovaniKorisnik.Uloga != Uloga.ADMIN)
            {
                ViewBag.AccessError = "Morate biti administrator da biste pristupili ovoj stranici.";
                return View("Error");
            }
            return View("AddManager");
        }

        #endregion

        #region POST metode

        // Metoda koja pravi rezervaciju za ulogovanog korisnika
        [HttpPost]
        public ActionResult Reserve(int id)
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }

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
                    TempData["SuccessMessage"] = "Rezervacija je uspešno izvršena!";
                }
            }
            BazaPodataka.SacuvajKorisnike();
            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.RezultatPretrageSmestaji = smestaji;

            return RedirectToAction("Index", "Details", new { id = id });
        }

        // Prijavljivanje
        [HttpPost]
        public ActionResult Login(string username, string password, string returnUrl)
        {
            if (BazaPodataka.UlogovaniKorisnik != null)
            {
                return RedirectToAction("Index", "Home");
            }

            var korisnici = BazaPodataka.Korisnici;
            foreach (var k in korisnici)
            {
                if (k.KorisnickoIme == username && k.Lozinka == password)
                {
                    BazaPodataka.UlogovaniKorisnik = k;
                    ViewBag.poruka = "";
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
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

        // Registracija
        [HttpPost]
        public ActionResult Register(string name, string surname, string email, DateTime dateOfBirth, string gender, string username, string password, string returnUrl)
        {
            if (BazaPodataka.UlogovaniKorisnik != null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname)
                || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(gender)
                || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)
                || dateOfBirth == null)
            {
                ViewBag.regPoruka = "Svi podaci su obavezni!";
                ViewBag.ReturnUrl = returnUrl;
                return View("Registration");
            }
            if (username.Length < 5)
            {
                ViewBag.regPoruka = "Korisničko ime mora imati barem 5 karaktera!";
                ViewBag.ReturnUrl = returnUrl;
                return View("Registration");
            }
            if (password.Length < 5)
            {
                ViewBag.regPoruka = "Lozinka mora imati barem 5 karaktera!";
                ViewBag.ReturnUrl = returnUrl;
                return View("Registration");
            }
            foreach (Korisnik k in BazaPodataka.Korisnici)
            {
                if (k.KorisnickoIme == username)
                {
                    ViewBag.regPoruka = "Korisničko ime je zauzeto!";
                    ViewBag.ReturnUrl = returnUrl;
                    return View("Registration");
                }
            }
            Korisnik noviKorisnik = new Korisnik(username, password, name, surname, gender, email, dateOfBirth, Uloga.TURISTA, new List<Rezervacija>(), new List<Aranzman>());
            BazaPodataka.Korisnici.Add(noviKorisnik);
            BazaPodataka.UlogovaniKorisnik = noviKorisnik;
            BazaPodataka.SacuvajKorisnike();
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        // Dodavanje komentara
        [HttpPost]
        public ActionResult AddComment(string TekstKomentara, string Ocena, string NazivSmestaja)
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }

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

        // Dodavanje menadzera
        [HttpPost]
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

        #endregion

        #region PUT metode

        // Izmena korisnickih podataka
        [HttpPut] 
        [Route("User/EditUser")] 
        public ActionResult EditUser([FromBody] KorisnikDTO userData)
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }

            Korisnik korisnik = BazaPodataka.UlogovaniKorisnik;
            if (userData.Username.Length < 5)
            {
                return Json(new { success = false, message = "Korisničko ime mora imati barem 5 karaktera!" });
            }
            if (!string.IsNullOrEmpty(userData.NewPassword) && userData.NewPassword.Length < 5)
            {
                return Json(new { success = false, message = "Lozinka mora imati barem 5 karaktera!" });
            }
            foreach (Korisnik k in BazaPodataka.Korisnici)
            {
                if (k.Equals(korisnik))
                {
                    continue;
                }
                if (k.KorisnickoIme == userData.Username)
                {
                    return Json(new { success = false, message = "Korisničko ime je zauzeto." });
                }
            }
            if (!string.IsNullOrEmpty(userData.Password) && !string.IsNullOrEmpty(userData.NewPassword))
            {
                if (userData.Password == korisnik.Lozinka)
                    korisnik.Lozinka = userData.NewPassword;
            }

            //korisnik.KorisnickoIme = userData.Username;
            korisnik.Ime = userData.Name;
            korisnik.Prezime = userData.Surname;
            korisnik.Email = userData.Email;
            korisnik.DatumRodjenja = userData.DateOfBirth;
            korisnik.Pol = userData.Gender;

            if (userData.Username != korisnik.KorisnickoIme)
            {
                foreach (var k in BazaPodataka.Korisnici)
                {
                    foreach (var rezervacija in k.Rezervacije)
                    {
                        if (rezervacija.KITuriste == korisnik.KorisnickoIme)
                        {
                            rezervacija.KITuriste = userData.Username;
                        }
                    }
                }

                foreach (var k in BazaPodataka.Komentari)
                {
                    if (k.IDTuriste == korisnik.KorisnickoIme)
                    {
                        k.IDTuriste = userData.Username;
                    }    
                }
                BazaPodataka.SacuvajKomentare();
            }
            korisnik.KorisnickoIme = userData.Username;

            BazaPodataka.SacuvajKorisnike();
            return Json(new { success = true, message = "Podaci su uspešno sačuvani." });
        }

        // Otkazivanje rezervacije
        [HttpPut]
        public ActionResult Cancel(string IdRezerv)
        {
            if (BazaPodataka.UlogovaniKorisnik == null)
            {
                ViewBag.AccessError = "Ulogujte se da biste pristupili ovoj stranici.";
                return View("Error");
            }

            foreach (var r in BazaPodataka.UlogovaniKorisnik.Rezervacije)
            {
                if (r.IDRezervacije == (new Guid(IdRezerv)))
                {
                    r.Status = Status.OTKAZANA;
                    r.SmestajnaJedinica.Zauzeta = false;

                    BazaPodataka.SacuvajAranzmane();
                    BazaPodataka.SacuvajKorisnike();

                    return Json(new { success = true, message = "Rezervacija je uspešno otkazana." });
                }
            }

            return Json(new { success = false, message = "Rezervacija nije pronađena." });
        }

        // Odobravanje komentara
        [HttpPut]
        [Route("User/ApproveComment/{idTuriste}/{smestajId}")]
        public ActionResult ApproveComment(string idTuriste, Guid smestajId)
        {
            var komentar = BazaPodataka.Komentari.FirstOrDefault(k => (k.IDTuriste == idTuriste) && (k.Smestaj.Id == smestajId));
            if (komentar != null)
            {
                komentar.StatusKomentara = StatusKomentara.ODOBREN;
                BazaPodataka.SacuvajKomentare();
                return Json(new { success = true, message = "Komentar je uspešno odobren." });
            }
            return Json(new { success = false, message = "Komentar nije pronađen." });
        }

        // Odbijanje komentara
        [HttpPut]
        [Route("User/RejectComment/{idTuriste}/{smestajId}")]
        public ActionResult RejectComment(string idTuriste, Guid smestajId)
        {
            var komentar = BazaPodataka.Komentari.FirstOrDefault(k => (k.IDTuriste == idTuriste) && (k.Smestaj.Id == smestajId));
            if (komentar != null)
            {
                komentar.StatusKomentara = StatusKomentara.ODBIJEN;
                BazaPodataka.SacuvajKomentare();
                return Json(new { success = true, message = "Komentar je odbijen." });
            }
            return Json(new { success = false, message = "Komentar nije pronađen." });
        }

        #endregion

    }
}