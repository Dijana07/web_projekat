using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using HttpDeleteAttribute = System.Web.Http.HttpDeleteAttribute;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;
using RouteAttribute = System.Web.Http.RouteAttribute;

namespace Projekat.Controllers
{
    // Kontorler koji je zaduzen za prikaz i izmenu aranzmana od strane menadzera
    // prikazuje aranzman, i upravlja svim izmenama u okviru aranzmana
    // (izmena/brisanje aranzmana, izmena/brisanje/dodavanje smestaja, izmena/brisanje/dodavanje smestajnih jedinica)

    // kada kod se napravi neka izmena, azuriraju se dve kolekcije u 'bazi'
    // Aranzmani su svi aranzmani u sistemu, svih menadzera, i sa SacuvajAranzmane() se cuvaju promene u aranzmani.json fajlu
    // SacuvajKorisnike() se koristi da bi se sacuvale promene i za trenutno prijavljenog korisnika, kako bi bile odmah vidljive i
    // promene se cuvaju u korisnici.json fajlu
    public class OfferController : Controller
    {
        #region GET metode

        // Dobavlja sve aranzmane za konkretnog, ulogovanog menadzera
        [HttpGet]
        public ActionResult AllOffers()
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

            List<Aranzman> aranzmani = BazaPodataka.UlogovaniKorisnik.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            BazaPodataka.RezultatPretrageAranzmani = aranzmani;
            return View();
        }


        // Filtrira i sortira aranzmane menadzera, na identican nacin kao i u obicnom prikazu svih aranzmana
        [HttpGet]
        public ActionResult FilterAranzmani(DateTime? DatumPocetkaMin, DateTime? DatumPocetkaMax,
            DateTime? DatumZavrsetkaMin, DateTime? DatumZavrsetkaMax,
            string TipPrevoza, string TipAranzmana, string Naziv, string Sortiranje)
        {
            var aranzmani = BazaPodataka.UlogovaniKorisnik.Aranzmani;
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

            return View("AllOffers");
        }

        // Filtrira i sortira smestaje i smestajne jedinice konkretnog aranzmana koji se menja
        [HttpGet]
        public ActionResult FilterSmestajaEdit(string NazivSmestaja, string TipSmestaja, string Bazen, string Spa, string WiFi, string Prilagodjeno, string SortiranjeSmestaja, string DonjaGranica, string GornjaGranica, string MinCena, string MaxCena, string KucniLjubimci, string SortiranjeJedinica, int id)
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            var aranzman = aranzmani.FirstOrDefault(a => a.Id == id);
            var smestaji = aranzman.Smestaji.AsQueryable();

            if (!string.IsNullOrEmpty(NazivSmestaja))
                smestaji = smestaji.Where(a => a.Naziv.ToLower().Contains(NazivSmestaja.ToLower()));

            if (!string.IsNullOrEmpty(TipSmestaja))
            {
                var tp = (TipSmestaja)Enum.Parse(typeof(TipSmestaja), TipSmestaja);
                smestaji = smestaji.Where(a => a.TipSmestaja == tp);
            }

            if (!string.IsNullOrEmpty(Bazen))
            {
                if (Bazen == "da")
                    smestaji = smestaji.Where(a => a.Bazen == true);
                else
                    smestaji = smestaji.Where(a => a.Bazen == false);
            }

            if (!string.IsNullOrEmpty(Spa))
            {
                if (Spa == "da")
                    smestaji = smestaji.Where(a => a.SpaCentar == true);
                else
                    smestaji = smestaji.Where(a => a.SpaCentar == false);
            }

            if (!string.IsNullOrEmpty(WiFi))
            {
                if (WiFi == "da")
                    smestaji = smestaji.Where(a => a.WiFi == true);
                else
                    smestaji = smestaji.Where(a => a.WiFi == false);
            }

            if (!string.IsNullOrEmpty(Prilagodjeno))
            {
                if (Prilagodjeno == "da")
                    smestaji = smestaji.Where(a => a.PrilagodjenoZaInv == true);
                else
                    smestaji = smestaji.Where(a => a.PrilagodjenoZaInv == false);
            }

            if (!string.IsNullOrEmpty(DonjaGranica))
            {
                var rezultat = new List<Smestaj>();
                int donjaGranica = Int32.Parse(DonjaGranica);

                foreach (Smestaj s in smestaji)
                {
                    var rezultatSJ = new List<SmestajnaJedinica>();
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica)
                    {
                        if (sj.BrojGostiju >= donjaGranica)
                        {
                            rezultatSJ.Add(sj);
                        }
                    }
                    if (rezultatSJ.Count > 0)
                    {
                        var noviSmestaj = new Smestaj
                        {
                            Naziv = s.Naziv,
                            TipSmestaja = s.TipSmestaja,
                            Bazen = s.Bazen,
                            SpaCentar = s.SpaCentar,
                            WiFi = s.WiFi,
                            PrilagodjenoZaInv = s.PrilagodjenoZaInv,
                            BrojZvezdica = s.BrojZvezdica,
                            PutanjeSlika = s.PutanjeSlika,
                            ListaSmestJedinica = rezultatSJ,
                            Obrisan = s.Obrisan
                        };
                        rezultat.Add(noviSmestaj);
                    }
                }
                smestaji = rezultat.AsQueryable();
            }

            if (!string.IsNullOrEmpty(GornjaGranica))
            {
                var rezultat = new List<Smestaj>();
                int gornjaGranica = Int32.Parse(GornjaGranica);

                foreach (Smestaj s in smestaji)
                {
                    var rezultatSJ = new List<SmestajnaJedinica>();
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica)
                    {
                        if (sj.BrojGostiju <= gornjaGranica)
                        {
                            rezultatSJ.Add(sj);
                        }
                    }
                    if (rezultatSJ.Count > 0)
                    {
                        var noviSmestaj = new Smestaj
                        {
                            Naziv = s.Naziv,
                            TipSmestaja = s.TipSmestaja,
                            Bazen = s.Bazen,
                            SpaCentar = s.SpaCentar,
                            WiFi = s.WiFi,
                            PrilagodjenoZaInv = s.PrilagodjenoZaInv,
                            BrojZvezdica = s.BrojZvezdica,
                            PutanjeSlika = s.PutanjeSlika,
                            ListaSmestJedinica = rezultatSJ,
                            Obrisan = s.Obrisan
                        };
                        rezultat.Add(noviSmestaj);
                    }
                }
                smestaji = rezultat.AsQueryable();
            }

            if (!string.IsNullOrEmpty(MinCena))
            {
                var rezultat = new List<Smestaj>();
                int minCena = Int32.Parse(MinCena);

                foreach (Smestaj s in smestaji)
                {
                    var rezultatSJ = new List<SmestajnaJedinica>();
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica)
                    {
                        if (sj.Cena >= minCena)
                        {
                            rezultatSJ.Add(sj);
                        }
                    }
                    if (rezultatSJ.Count > 0)
                    {
                        var noviSmestaj = new Smestaj
                        {
                            Naziv = s.Naziv,
                            TipSmestaja = s.TipSmestaja,
                            Bazen = s.Bazen,
                            SpaCentar = s.SpaCentar,
                            WiFi = s.WiFi,
                            PrilagodjenoZaInv = s.PrilagodjenoZaInv,
                            BrojZvezdica = s.BrojZvezdica,
                            PutanjeSlika = s.PutanjeSlika,
                            ListaSmestJedinica = rezultatSJ,
                            Obrisan = s.Obrisan
                        };
                        rezultat.Add(noviSmestaj);
                    }
                }
                smestaji = rezultat.AsQueryable();
            }

            if (!string.IsNullOrEmpty(MaxCena))
            {
                var rezultat = new List<Smestaj>();
                int maxCena = Int32.Parse(MaxCena);

                foreach (Smestaj s in smestaji)
                {
                    var rezultatSJ = new List<SmestajnaJedinica>();
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica)
                    {
                        if (sj.Cena <= maxCena)
                        {
                            rezultatSJ.Add(sj);
                        }
                    }
                    if (rezultatSJ.Count > 0)
                    {
                        var noviSmestaj = new Smestaj
                        {
                            Naziv = s.Naziv,
                            TipSmestaja = s.TipSmestaja,
                            Bazen = s.Bazen,
                            SpaCentar = s.SpaCentar,
                            WiFi = s.WiFi,
                            PrilagodjenoZaInv = s.PrilagodjenoZaInv,
                            BrojZvezdica = s.BrojZvezdica,
                            PutanjeSlika = s.PutanjeSlika,
                            ListaSmestJedinica = rezultatSJ,
                            Obrisan = s.Obrisan
                        };
                        rezultat.Add(noviSmestaj);
                    }
                }
                smestaji = rezultat.AsQueryable();
            }

            if (!string.IsNullOrEmpty(KucniLjubimci))
            {
                var rezultat = new List<Smestaj>();
                bool uslov = true;

                if (KucniLjubimci == "ne")
                    uslov = false;

                foreach (Smestaj s in smestaji)
                {
                    var rezultatSJ = new List<SmestajnaJedinica>();
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica)
                    {
                        if (sj.KucniLjubimci == uslov)
                        {
                            rezultatSJ.Add(sj);
                        }
                    }
                    if (rezultatSJ.Count > 0)
                    {
                        var noviSmestaj = new Smestaj
                        {
                            Naziv = s.Naziv,
                            TipSmestaja = s.TipSmestaja,
                            Bazen = s.Bazen,
                            SpaCentar = s.SpaCentar,
                            WiFi = s.WiFi,
                            PrilagodjenoZaInv = s.PrilagodjenoZaInv,
                            BrojZvezdica = s.BrojZvezdica,
                            PutanjeSlika = s.PutanjeSlika,
                            ListaSmestJedinica = rezultatSJ,
                            Obrisan = s.Obrisan
                        };
                        rezultat.Add(noviSmestaj);
                    }
                }
                smestaji = rezultat.AsQueryable();
            }

            switch (SortiranjeSmestaja)
            {
                case "naziv_rastuce":
                    smestaji = smestaji.OrderBy(a => a.Naziv); break;
                case "naziv_opadajuce":
                    smestaji = smestaji.OrderByDescending(a => a.Naziv); break;
                case "br_sm_jed_rastuce":
                    smestaji = smestaji.OrderBy(a => a.ListaSmestJedinica.Count); break;
                case "br_sm_jed_opadajuce":
                    smestaji = smestaji.OrderByDescending(a => a.ListaSmestJedinica.Count); break;
                case "br_sl_sm_jed_rastuce":
                    smestaji = smestaji.OrderBy(a => a.BrSlobodnihJedinica()); break;
                case "br_sl_sm_jed_opadajuce":
                    smestaji = smestaji.OrderByDescending(a => a.BrSlobodnihJedinica()); break;
                default:
                    smestaji = smestaji.OrderBy(a => a.BrojZvezdica); break;
            }

            switch (SortiranjeJedinica)
            {
                case "cena_rastuce":
                    {
                        foreach (var s in smestaji)
                        {
                            s.ListaSmestJedinica = s.ListaSmestJedinica.OrderBy(a => a.Cena).ToList();
                        }
                        break;
                    }
                case "cena_opadajuce":
                    {
                        foreach (var s in smestaji)
                        {
                            s.ListaSmestJedinica = s.ListaSmestJedinica.OrderByDescending(a => a.Cena).ToList();
                        }
                        break;
                    }
                case "br_gostiju_rastuce":
                    {
                        foreach (var s in smestaji)
                        {
                            s.ListaSmestJedinica = s.ListaSmestJedinica.OrderBy(a => a.BrojGostiju).ToList();
                        }
                        break;
                    }
                case "br_gostiju_opadajuce":
                    {
                        foreach (var s in smestaji)
                        {
                            s.ListaSmestJedinica = s.ListaSmestJedinica.OrderByDescending(a => a.BrojGostiju).ToList();
                        }
                        break;
                    }
                default:
                    {
                        foreach (var s in smestaji)
                        {
                            s.ListaSmestJedinica = s.ListaSmestJedinica.OrderBy(a => a.Cena).ToList();
                        }
                        break;
                    }
            }

            BazaPodataka.RezultatPretrageSmestaji = smestaji.ToList();

            return View("EditOffer", aranzman);
        }


        // Prikazuje stranicu za izmenu aranzmana sa ID-em {id}
        [HttpGet]
        public ActionResult EditOffer(int id)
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

            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            var aranzman = aranzmani.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
                return HttpNotFound();

            BazaPodataka.RezultatPretrageSmestaji = aranzman.Smestaji;

            return View("EditOffer", aranzman);
        }

        // Prikazuje stranicu za dodavanje novog aranzmana
        public ActionResult AddOfferForm()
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
            return View("AddOffer");
        }

        #endregion

        #region POST metode

        // Metoda koja dodaje novi smestaj
        [HttpPost]
        public ActionResult AddAccomodation(string Naziv, string Tip, int? Zvezdice, string Bazen, string SpaCentar,
            string WiFi, string Prilagodjeno, List<decimal> Cena, List<int> BrGostiju, List<string> Ljubimci, List<HttpPostedFileBase> AccomodationImages, int id)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);

            if (Cena == null || Cena.Count == 0 || Ljubimci == null || Ljubimci.Count == 0 || BrGostiju == null || BrGostiju.Count == 0)
            {
                ViewBag.ErrorMessage = "Mora postojati najmanje jedna smeštajna jedinica. Da dodate smeštajnu jednicu pritisnite dugme \"Dodaj\" u okviru forme za unos smeštajne jedinice.";
                return View("EditOffer", aranzman);
            }

            if (string.IsNullOrWhiteSpace(Naziv) || string.IsNullOrWhiteSpace(Tip) || !Zvezdice.HasValue ||
                string.IsNullOrWhiteSpace(Bazen) || string.IsNullOrWhiteSpace(SpaCentar) ||
                string.IsNullOrWhiteSpace(WiFi) || string.IsNullOrWhiteSpace(Prilagodjeno) || AccomodationImages == null || AccomodationImages.Count == 0)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti pre nego dodate smeštaj.";
                return View("EditOffer", aranzman);
            }

            for (int i = 0; i < Cena.Count - 1; i++)
            {
                if (Cena[i] <= 0 || BrGostiju[i] <= 0 || Ljubimci[i] == "nista")
                {
                    ViewBag.ErrorMessage = "Svi podaci o smeštajnim jedinicama moraju biti popunjeni i validni.";
                    return View("EditOffer", aranzman);
                }


            }

            List<SmestajnaJedinica> jedinice = new List<SmestajnaJedinica>();
            for (int i = 0; i < Cena.Count - 1; i++)
            {
                jedinice.Add(new SmestajnaJedinica
                {
                    Cena = Cena[i],
                    BrojGostiju = BrGostiju[i],
                    KucniLjubimci = Ljubimci[i].ToUpper() == "DA",
                    Zauzeta = false,
                    Obrisana = false,
                    IdJedinice = Guid.NewGuid()
                });
            }

            var noviSmestaj = new Smestaj(
                tipSmestaja: (TipSmestaja)Enum.Parse(typeof(TipSmestaja), Tip),
                naziv: Naziv,
                brojZvezdica: Zvezdice.Value,
                bazen: Bazen.ToUpper() == "DA",
                spaCentar: SpaCentar.ToUpper() == "DA",
                prilagodjenoZaInv: Prilagodjeno.ToUpper() == "DA",
                wiFi: WiFi.ToUpper() == "DA",
                listaSmestJedinica: jedinice,
                obrisan: false,
                putanjeSlika: new List<string>(),
                id: Guid.NewGuid()
            );

            foreach (var file in AccomodationImages)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string putanjaDoFoldera = Server.MapPath("~/Content/smestaji/");
                    string nazivFajla = Guid.NewGuid() + Path.GetFileName(file.FileName);
                    string putanja = putanjaDoFoldera + nazivFajla;
                    file.SaveAs(putanja);
                    noviSmestaj.PutanjeSlika.Add("smestaji/" + nazivFajla);
                }
            }

            if (aranzman != null)
            {
                aranzman.Smestaji.Add(noviSmestaj);

                foreach (var k in BazaPodataka.Korisnici)
                {
                    foreach (var rezervacija in k.Rezervacije)
                    {
                        if (rezervacija.Aranzman.Id == id)
                        {       
                            rezervacija.Aranzman = aranzman;
                        }
                    }
                }
                BazaPodataka.SacuvajKorisnike();
            }

            aranzman = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman != null)
            {
                aranzman.Smestaji.Add(noviSmestaj);
                BazaPodataka.SacuvajAranzmane();
            }

            TempData["SuccessMessage"] = "Uspešno ste dodali novi smeštaj.";
            return RedirectToAction("EditOffer", aranzman);
        }


        // Metoda koja dodaje novu smestajnu jednicu (sobu) za neki smestaj
        [HttpPost]
        public ActionResult AddNewRoom(int id, string smNaziv, List<SmestajnaJedinica> smestajneJedinice)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return HttpNotFound();
            }

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == smNaziv);
            if (smestaj == null)
            {
                return HttpNotFound();
            }

            var aranzman1 = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman1 == null)
            {
                return HttpNotFound();
            }
            var smestaj1 = aranzman1.Smestaji.FirstOrDefault(s => s.Naziv == smNaziv);
            if (smestaj1 == null)
            {
                return HttpNotFound();
            }

            if (smestajneJedinice.Count == 1)
            { 
                ViewBag.ErrorMessage = "Da dodate smeštajnu jednicu pritisnite dugme \"Dodaj\" u okviru forme za unos smeštajne jedinice.";
                return View("EditOffer", aranzman1);
            }

            for (int i = 0; i < smestajneJedinice.Count - 1; i++)
            {
                if (smestajneJedinice[i].BrojGostiju < 0 || smestajneJedinice[i].BrojGostiju == null ||
                    smestajneJedinice[i].Cena < 0 || smestajneJedinice[i].Cena == null)
                {
                    ViewBag.ErrorMessage = "Pre nego dodate novu smeštajnu jedinicu, svi podaci moraju biti uneti.";
                    return View("EditOffer", aranzman1);
                }
            }

            for (int i = 0; i < smestajneJedinice.Count - 1; i++)
            {
                smestajneJedinice[i].IdJedinice = Guid.NewGuid();
                smestajneJedinice[i].Obrisana = false;
                smestajneJedinice[i].Zauzeta = false;
                smestaj.ListaSmestJedinica.Add(smestajneJedinice[i]);
                smestaj1.ListaSmestJedinica.Add(smestajneJedinice[i]);
            }

            foreach (var k in BazaPodataka.Korisnici)
            {
                foreach (var rezervacija in k.Rezervacije)
                {
                    if (rezervacija.Aranzman.Id == id)
                    {
                        rezervacija.Aranzman = aranzman;
                    }
                }
            }

            TempData["SuccessMessage"] = "Uspešno ste dodali novu smeštajnu jedinicu.";
            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return RedirectToAction("EditOffer", aranzman1);
        }
      
        // MEtoda koja dodaje novi aranzman
        [HttpPost]
        public ActionResult AddOffer(string Lokacija, DateTime DatumPocetka, DateTime DatumZavrsetka, string Opis,
                                    string Program, TipPrevoza TipPrevoza, TipAranzmana TipAranzmana, int MaxBrojPutnika,
                                       HttpPostedFileBase file, string Naziv, string NazivSmestaja, string Tip, int? Zvezdice,
                                       string Bazen, string SpaCentar, string WiFi, string Prilagodjeno, List<decimal> Cena,
                                       List<int> BrGostiju, List<string> Ljubimci, List<HttpPostedFileBase> AccomodationImages)
        {
            if (string.IsNullOrEmpty(Naziv) || string.IsNullOrEmpty(Lokacija) || string.IsNullOrEmpty(Opis) ||
                string.IsNullOrEmpty(Program) || MaxBrojPutnika <= 0 ||
               DatumPocetka == DateTime.MinValue || DatumZavrsetka == DateTime.MinValue
               || file == null || file.ContentLength <= 0)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti, uključujući ispravne datume. Maksimalan broj putnika mora biti veći od 0.";
                return View("AddOffer");
            }

            if (Cena == null || Cena.Count == 0 || Ljubimci == null || Ljubimci.Count == 0 || BrGostiju == null || BrGostiju.Count == 0)
            {
                ViewBag.ErrorMessage = "Mora postojati najmanje jedna smeštajna jedinica. Da dodate smeštajnu jednicu pritisnite dugme \"Dodaj\" u okviru forme za unos smeštajne jedinice.";
                return View("AddOffer");
            }

            if (string.IsNullOrWhiteSpace(Naziv) || string.IsNullOrWhiteSpace(Tip) || !Zvezdice.HasValue ||
                string.IsNullOrWhiteSpace(Bazen) || string.IsNullOrWhiteSpace(SpaCentar) ||
                string.IsNullOrWhiteSpace(WiFi) || string.IsNullOrWhiteSpace(Prilagodjeno) || AccomodationImages == null || AccomodationImages.Count == 0)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti pre nego dodate smeštaj.";
                return View("AddOffer");
            }

            for (int i = 0; i < Cena.Count - 1; i++)
            {
                if (Cena[i] <= 0 || BrGostiju[i] <= 0 || Ljubimci[i] == "nista")
                {
                    ViewBag.ErrorMessage = "Svi podaci o smeštajnim jedinicama moraju biti popunjeni i validni.";
                    return View("AddOffer");
                }


            }

            List<SmestajnaJedinica> jedinice = new List<SmestajnaJedinica>();
            for (int i = 0; i < Cena.Count - 1; i++)
            {
                jedinice.Add(new SmestajnaJedinica
                {
                    Cena = Cena[i],
                    BrojGostiju = BrGostiju[i],
                    KucniLjubimci = Ljubimci[i].ToUpper() == "DA",
                    Zauzeta = false,
                    Obrisana = false,
                    IdJedinice = Guid.NewGuid()
                });
            }

            var noviSmestaj = new Smestaj(
                tipSmestaja: (TipSmestaja)Enum.Parse(typeof(TipSmestaja), Tip),
                naziv: Naziv,
                brojZvezdica: Zvezdice.Value,
                bazen: Bazen.ToUpper() == "DA",
                spaCentar: SpaCentar.ToUpper() == "DA",
                prilagodjenoZaInv: Prilagodjeno.ToUpper() == "DA",
                wiFi: WiFi.ToUpper() == "DA",
                listaSmestJedinica: jedinice,
                obrisan: false,
                putanjeSlika: new List<string>(),
                id: Guid.NewGuid()
            );

            foreach (var file1 in AccomodationImages)
            {
                if (file1 != null && file1.ContentLength > 0)
                {
                    string putanjaDoFoldera1 = Server.MapPath("~/Content/smestaji/");
                    string nazivFajla1 = Guid.NewGuid() + Path.GetFileName(file1.FileName);
                    string putanja = putanjaDoFoldera1 + nazivFajla1;
                    file1.SaveAs(putanja);
                    noviSmestaj.PutanjeSlika.Add("smestaji/" + nazivFajla1);
                }
            }

            Aranzman noviAranzman = new Aranzman
            {
                Naziv = Naziv,
                Lokacija = Lokacija,
                DatumPocetka = DatumPocetka,
                DatumZavrsetka = DatumZavrsetka,
                Opis = Opis,
                Program = Program,
                TipPrevoza = TipPrevoza,
                TipAranzmana = TipAranzmana,
                MaxBrojPutnika = MaxBrojPutnika,
                Obrisan = false,
                Id = new Random().Next(),
                PutanjaPostera = "",
                Smestaji = new List<Smestaj>()
            };

            noviAranzman.Smestaji.Add(noviSmestaj);

            string putanjaDoFoldera = Server.MapPath("~/Content/images/");
            string nazivFajla = Path.GetFileName(file.FileName);
            string putanjaDoFajla = Path.Combine(putanjaDoFoldera, nazivFajla);

            file.SaveAs(putanjaDoFajla);
            noviAranzman.PutanjaPostera = "images/" + nazivFajla;


            BazaPodataka.Aranzmani.Add(noviAranzman);
            BazaPodataka.SacuvajAranzmane();

            BazaPodataka.UlogovaniKorisnik.Aranzmani.Add(noviAranzman);
            BazaPodataka.SacuvajKorisnike();

            return RedirectToAction("AllOffers", "Offer");
        }

        // MEtoda koja menja sliku aranzmana
        [HttpPost]
        [Route("Offer/UpdatePoster/{id}")]
        public ActionResult UpdatePoster(int id, HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
            {
                return Json(new { success = false, message = "Fajl sa slikom nije poslat." });
            }

            var postojeciAranzman = BazaPodataka.Aranzmani.Find(a => a.Id == id);
            if (postojeciAranzman == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }

            try
            {
                string putanjaDoFoldera = Server.MapPath("~/Content/images/");
                string nazivFajla = Path.GetFileName(file.FileName);
                string putanjaDoFajla = Path.Combine(putanjaDoFoldera, nazivFajla);

                file.SaveAs(putanjaDoFajla);
                postojeciAranzman.PutanjaPostera = "images/" + nazivFajla;

                var index = BazaPodataka.Aranzmani.IndexOf(postojeciAranzman);
                if (index != -1)
                {
                    BazaPodataka.Aranzmani[index] = postojeciAranzman;
                    BazaPodataka.SacuvajAranzmane();
                }

                var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.Find(a => a.Id == id);
                index = BazaPodataka.UlogovaniKorisnik.Aranzmani.IndexOf(aranzman);
                if (index != -1)
                {
                    BazaPodataka.UlogovaniKorisnik.Aranzmani[index] = postojeciAranzman;
                    foreach (var k in BazaPodataka.Korisnici)
                    {
                        foreach (var rezervacija in k.Rezervacije)
                        {
                            if (rezervacija.Aranzman.Id == id)
                            {
                                rezervacija.Aranzman = postojeciAranzman;
                            }
                        }
                    }
                    BazaPodataka.SacuvajKorisnike();
                }

                return Json(new { success = true, message = "Poster je uspešno ažuriran." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Greška pri čuvanju fajla: " + ex.Message });
            }
        }

        #endregion

        #region DELETE metode

        // MEtoda koja brise aranzman ako nema nijednu aktivnu rezervaciju
        [HttpDelete]
        [Route("Offer/DeleteOffer/{id}")]
        public ActionResult DeleteOffer(int id)
        {
            var trazeniAr = BazaPodataka.Aranzmani.Find(a => a.Id == id);
            if (trazeniAr != null)
            {
                foreach (var s in trazeniAr.Smestaji)
                {
                    if (s.BrSlobodnihJedinica() != s.ListaSmestJedinica.Count)
                    {
                        //ViewBag.ErrorMessage = "Postoji rezervacija za ovaj aranžman, ne možete ga obrisati.";
                        return Json(new { success = false, message = "Postoji rezervacija za ovaj aranžman, ne možete ga obrisati." });
                    }
                }

                foreach (var s in trazeniAr.Smestaji)
                {
                    foreach (var sj in s.ListaSmestJedinica)
                    {
                        sj.Obrisana = true;
                    }
                    s.Obrisan = true;
                }

                trazeniAr.Obrisan = true;
                BazaPodataka.SacuvajAranzmane();
            }

            trazeniAr = BazaPodataka.UlogovaniKorisnik.Aranzmani.Find(a => a.Id == id);
            if (trazeniAr != null)
            {
                foreach (var s in trazeniAr.Smestaji)
                {
                    if (s.BrSlobodnihJedinica() != s.ListaSmestJedinica.Count)
                    {
                        //ViewBag.ErrorMessage = "Postoji rezervacija za ovaj aranžman, ne možete ga obrisati.";
                        return Json(new { success = false, message = "Postoji rezervacija za ovaj aranžman, ne možete ga obrisati." });
                    }
                }
                trazeniAr.Obrisan = true;
                BazaPodataka.SacuvajKorisnike();
            }
            return Json(new { success = true });
        }

        // Metoda koja brise smestaj ako nema nijednu aktivnu rezervaciju
        [HttpDelete]
        [Route("Offer/DeleteAccomodation")]
        public ActionResult DeleteAccomodation([FromBody] SmestajRequest request)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == request.id);
            if (aranzman == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }
            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == request.idSmestaja);
            if (smestaj == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

            var aranzman1 = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == request.id);
            if (aranzman1 == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }
            var smestaj1 = aranzman1.Smestaji.FirstOrDefault(s => s.Id == request.idSmestaja);
            if (smestaj1 == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

       
            foreach (var rezervacija in BazaPodataka.RezervacijeZaMenadzera())
            {
                var sm = rezervacija.Aranzman.Smestaji.FirstOrDefault(s => s.Id == request.idSmestaja);
                if (sm != null && sm.ListaSmestJedinica.FirstOrDefault(s => s.IdJedinice == rezervacija.SmestajnaJedinica.IdJedinice) != null 
                        && rezervacija.Status == Status.AKTIVNA)
                {
                    return Json(new { success = false, message = "Ne možete izbrisati smeštaj za koji postoje rezervacije." });
                }
            }


            foreach (var sj in smestaj.ListaSmestJedinica)
            {
                sj.Obrisana = true;
            }
            smestaj.Obrisan = true;

            foreach (var sj in smestaj1.ListaSmestJedinica)
            {
                sj.Obrisana = true;
            }
            smestaj1.Obrisan = true;

            foreach (var k in BazaPodataka.Korisnici)
            {
                foreach (var rezervacija in k.Rezervacije)
                {
                    if (rezervacija.Aranzman.Id == request.id)
                    {
                        rezervacija.Aranzman = aranzman;
                    }
                }
            }

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return Json(new { success = true });
        }

        // MEtoda koja brise sobu, ne proverava se da li je zauzeta
        // zato sto se za zauzete sobe ne prikazuje dugme Obrisi koje je povezano sa ovom metodom
        [HttpDelete]
        [Route("Offer/DeleteRoom")]
        public ActionResult DeleteRoom([FromBody] DeleteRoomRequest request)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == request.aranzmanId);
            if (aranzman == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == request.smestajNaziv);
            if (smestaj == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

            var jedinica = smestaj.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == request.jedinicaId);
            if (jedinica == null)
            {
                return Json(new { success = false, message = "Smeštajna jedinica nije pronađena." });
            }

            var aranzman1 = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == request.aranzmanId);
            if (aranzman1 == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }
            var smestaj1 = aranzman1.Smestaji.FirstOrDefault(s => s.Naziv == request.smestajNaziv);
            if (smestaj1 == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

            var jedinica1 = smestaj1.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == request.jedinicaId);
            if (jedinica1 == null)
            {
                return Json(new { success = false, message = "Smeštajna jedinica nije pronađena." });
            }

            jedinica.Obrisana = true;
            jedinica1.Obrisana = true;

            foreach (var k in BazaPodataka.Korisnici)
            {
                foreach (var rezervacija in k.Rezervacije)
                {
                    if (rezervacija.Aranzman.Id == request.aranzmanId)
                    {
                        rezervacija.Aranzman = aranzman;
                    }
                }
            }

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return Json(new { success = true, redirectUrl = Url.Action("EditOffer", "Offer", new { id = request.aranzmanId }) });
        }

        #endregion

        #region PUT metode

        // Metoda za izmenu aranzmana
        [HttpPut]
        [Route("Offer/UpdateOffer/{id}")]
        public ActionResult UpdateOffer(int id, [FromBody] Aranzman model)
        {
            if (string.IsNullOrEmpty(model.Lokacija) || string.IsNullOrEmpty(model.Opis) ||
                string.IsNullOrEmpty(model.Program) || model.MaxBrojPutnika <= 0 ||
                model.DatumPocetka == DateTime.MinValue || model.DatumZavrsetka == DateTime.MinValue)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti, uključujući ispravne datume. Maksimalan broj putnika mora biti veći od 0.";
                return View("EditOffer", model);
            }

            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            var postojeciAranzman = aranzmani.Find(a => a.Id == id);

            if (postojeciAranzman == null)
            {
                return HttpNotFound();
            }

            postojeciAranzman.Lokacija = model.Lokacija;
            postojeciAranzman.DatumPocetka = model.DatumPocetka;
            postojeciAranzman.DatumZavrsetka = model.DatumZavrsetka;
            postojeciAranzman.Opis = model.Opis;
            postojeciAranzman.Program = model.Program;
            postojeciAranzman.TipPrevoza = model.TipPrevoza;
            postojeciAranzman.TipAranzmana = model.TipAranzmana;
            postojeciAranzman.MaxBrojPutnika = model.MaxBrojPutnika;

            var index = aranzmani.IndexOf(postojeciAranzman);
            if (index != -1)
            {
                BazaPodataka.Aranzmani[index] = postojeciAranzman;
                BazaPodataka.SacuvajAranzmane();
            }

            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.Find(a => a.Id == id);
            index = BazaPodataka.UlogovaniKorisnik.Aranzmani.IndexOf(aranzman);
            if (index != -1)
            {
                BazaPodataka.UlogovaniKorisnik.Aranzmani[index] = postojeciAranzman;
                foreach (var k in BazaPodataka.Korisnici)
                {
                    foreach (var rezervacija in k.Rezervacije)
                    {
                        if (rezervacija.Aranzman.Id == id)
                        {
                            rezervacija.Aranzman = postojeciAranzman;
                        }
                    }
                }
                BazaPodataka.SacuvajKorisnike();
            }

            return Json(new { success = true, message = "Aranžman je uspešno ažuriran." });
        }

        // MEtoda za izmenu smestaja
        [HttpPut]
        [Route("Offer/EditAccomodation/{id}")]
        public ActionResult EditAccomodation(int id, [FromBody] SmestajDTO smestajData)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }
            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == smestajData.OriginalniNaziv);
            if (smestaj == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

            aranzman = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }
            var smestaj1 = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == smestajData.OriginalniNaziv);
            if (smestaj1 == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

            if (string.IsNullOrWhiteSpace(smestajData.Naziv) || string.IsNullOrWhiteSpace(smestajData.TipSmestaja) || smestajData.BrojZvezdica < 0 || smestajData.BrojZvezdica > 5)
            {
                return Json(new { success = false, message = "Svi podaci moraju biti ispravno uneti." });
            }

            smestaj.Naziv = smestajData.Naziv;
            smestaj.BrojZvezdica = smestajData.BrojZvezdica;
            smestaj.Bazen = smestajData.Bazen;
            smestaj.SpaCentar = smestajData.SpaCentar;
            smestaj.WiFi = smestajData.WiFi;
            smestaj.PrilagodjenoZaInv = smestajData.PrilagodjenoZaInv;
            smestaj.TipSmestaja = (TipSmestaja)Enum.Parse(typeof(TipSmestaja), smestajData.TipSmestaja);
            smestaj1.Naziv = smestajData.Naziv;
            smestaj1.BrojZvezdica = smestajData.BrojZvezdica;
            smestaj1.Bazen = smestajData.Bazen;
            smestaj1.SpaCentar = smestajData.SpaCentar;
            smestaj1.WiFi = smestajData.WiFi;
            smestaj1.PrilagodjenoZaInv = smestajData.PrilagodjenoZaInv;
            smestaj1.TipSmestaja = (TipSmestaja)Enum.Parse(typeof(TipSmestaja), smestajData.TipSmestaja);

            foreach (var k in BazaPodataka.Korisnici)
            {
                foreach (var rezervacija in k.Rezervacije)
                {
                    if (rezervacija.Aranzman.Id == id)
                    {
                        rezervacija.Aranzman = aranzman;
                    }
                }
            }

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return Json(new { success = true, message = "Smeštaj je uspešno izmenjen." });
        }

        // Metoda za izmenu sobe tj. smestajne jedinice
        [HttpPut]
        [Route("Offer/EditRoom/{id}")]
        public ActionResult EditRoom(int id, [FromBody] SmestajnaJedinicaDTO jedinicaData)
        {
            if (jedinicaData == null)
            {
                return Json(new { success = false, message = "Neispravni podaci poslati." });
            }

            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }

            if (jedinicaData.Cena < 0 || jedinicaData.BrojGostiju < 0)
            {
                return Json(new { success = false, message = "Cena i broj gostiju moraju biti pozitivni brojevi." });
            }

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == jedinicaData.SmestajNaziv);
            if (smestaj == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

            var jedinica = smestaj.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == jedinicaData.SmestajnaJedinicaId);
            if (jedinica == null)
            {
                return Json(new { success = false, message = "Smeštajna jedinica nije pronađena." });
            }

            var aranzman1 = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman1 == null)
            {
                return Json(new { success = false, message = "Aranžman nije pronađen." });
            }
            var smestaj1 = aranzman1.Smestaji.FirstOrDefault(s => s.Naziv == jedinicaData.SmestajNaziv);
            if (smestaj1 == null)
            {
                return Json(new { success = false, message = "Smeštaj nije pronađen." });
            }

            var jedinica1 = smestaj1.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == jedinicaData.SmestajnaJedinicaId);
            if (jedinica1 == null)
            {
                return Json(new { success = false, message = "Smeštajna jedinica nije pronađena." });
            }

            jedinica.BrojGostiju = jedinicaData.BrojGostiju;
            jedinica1.BrojGostiju = jedinicaData.BrojGostiju;

            jedinica.KucniLjubimci = jedinicaData.Ljubimci;
            jedinica1.KucniLjubimci = jedinicaData.Ljubimci;

            jedinica.Cena = jedinicaData.Cena;
            jedinica1.Cena = jedinicaData.Cena;

            foreach (var k in BazaPodataka.Korisnici)
            {
                foreach (var rezervacija in k.Rezervacije)
                {
                    if (rezervacija.Aranzman.Id == id)
                    {
                        rezervacija.Aranzman = aranzman;
                    }
                }
            }

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return Json(new { success = true, message = "Smeštajna jedinica je uspešno izmenjena." });
        }

        #endregion
    }

    // Ovo su pomocne strukture koje se koriste za prenosenje informacija sa fronta na back
    // male su, zato nisu izdvojene u posebne klase kao ostali DTOs
    #region Requests
    public class SmestajRequest
    {
        public int id { get; set; }
        public Guid idSmestaja { get; set; }
    }

    public class DeleteRoomRequest
    {
        public int aranzmanId { get; set; }
        public Guid jedinicaId { get; set; }
        public string smestajNaziv { get; set; }
    }

    #endregion
}