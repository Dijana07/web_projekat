using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Projekat.Controllers
{
    public class OfferController : Controller
    {
        public ActionResult AllOffers()
        {
            List<Aranzman> aranzmani = BazaPodataka.UlogovaniKorisnik.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            BazaPodataka.RezultatPretrageAranzmani = aranzmani;
            return View();
        }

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
                rezultat = rezultat.Where(a => a.Lokacija.ToLower().Contains(Naziv.ToLower()));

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

        public ActionResult EditOffer(int id)
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            var aranzman = aranzmani.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
                return HttpNotFound();

            BazaPodataka.RezultatPretrageSmestaji = aranzman.Smestaji;

            return View("EditOffer", aranzman);
        }

        // GET: Details/FilterSmestajaEdit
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

        [HttpPost]
        public ActionResult Edit(int id, Aranzman model, HttpPostedFileBase file)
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

            if (file != null && file.ContentLength > 0)
            {
                string putanjaDoFoldera = Server.MapPath("~/Content/images/");
                string nazivFajla = Path.GetFileName(file.FileName);
                string putanjaDoFajla = Path.Combine(putanjaDoFoldera, nazivFajla);

                file.SaveAs(putanjaDoFajla);
                postojeciAranzman.PutanjaPostera = "images/" + nazivFajla;
            }
            else
            {
                postojeciAranzman.PutanjaPostera = model.PutanjaPostera;
            }

            var index = aranzmani.IndexOf(postojeciAranzman);
            if (index != -1)
            {
                BazaPodataka.Aranzmani[index] = postojeciAranzman;
                BazaPodataka.SacuvajAranzmane();
            }

            index = BazaPodataka.UlogovaniKorisnik.Aranzmani.IndexOf(postojeciAranzman);
            if (index != -1)
            {
                BazaPodataka.UlogovaniKorisnik.Aranzmani[index] = postojeciAranzman;
                BazaPodataka.SacuvajKorisnike();
            }

            return View("AllOffers");
        }

        [HttpPost]
        public ActionResult DeleteOffer(int id)
        {
            var trazeniAr = BazaPodataka.Aranzmani.Find(a => a.Id == id);
            if (trazeniAr != null)
            {
                foreach (var s in trazeniAr.Smestaji)
                {
                    if (s.BrSlobodnihJedinica() != s.ListaSmestJedinica.Count)
                    {
                        ViewBag.ErrorMessage = "Postoji rezervacija za ovaj aranžman, ne možete ga obrisati.";
                        return View("EditOffer", trazeniAr);
                    }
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
                        ViewBag.ErrorMessage = "Postoji rezervacija za ovaj aranžman, ne možete ga obrisati.";
                        return View("EditOffer", trazeniAr);
                    }
                }
                trazeniAr.Obrisan = true;
                BazaPodataka.SacuvajKorisnike();
            }
            return RedirectToAction("AllOffers");
        }

        [HttpPost]
        public ActionResult AddAccomodation(string Naziv, string Tip, int? Zvezdice, string Bazen, string SpaCentar,
            string WiFi, string Prilagodjeno, List<decimal> Cena, List<int> BrGostiju, List<string> Ljubimci, List<HttpPostedFileBase> AccomodationImages, int id)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (string.IsNullOrWhiteSpace(Naziv) || string.IsNullOrWhiteSpace(Tip) || !Zvezdice.HasValue ||
                string.IsNullOrWhiteSpace(Bazen) || string.IsNullOrWhiteSpace(SpaCentar) ||
                string.IsNullOrWhiteSpace(WiFi) || string.IsNullOrWhiteSpace(Prilagodjeno) || Cena == null ||
                Cena.Count == 0 || Ljubimci == null || Ljubimci.Count == 0 || BrGostiju == null ||
                BrGostiju.Count == 0 || AccomodationImages == null || AccomodationImages.Count == 0)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti pre nego dodate smeštaj, kao i najmanje jedna smeštajna jedinica.";
                return View("EditOffer", aranzman);
            }

            for (int i = 0; i < Cena.Count - 1; i++)
            {
                if (Cena[i] <= 0 || BrGostiju[i] <= 0 || string.IsNullOrWhiteSpace(Ljubimci[i]))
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
                putanjeSlika: new List<string>()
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
                BazaPodataka.SacuvajKorisnike();
            }

            aranzman = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman != null)
            {
                aranzman.Smestaji.Add(noviSmestaj);
                BazaPodataka.SacuvajAranzmane();
            }

            return RedirectToAction("EditOffer", aranzman);
        }

        [HttpPost]
        public ActionResult ApproveComment(string idTuriste, string smestajNaziv, string tekstKomentara, int id)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            var komentar = BazaPodataka.Komentari.FirstOrDefault(k => (k.IDTuriste == idTuriste) && (k.Tekst == tekstKomentara)
                    && (k.Smestaj.Naziv == smestajNaziv));
            if (komentar != null)
            {
                komentar.StatusKomentara = StatusKomentara.ODOBREN;
                BazaPodataka.SacuvajKomentare();
            }
            return RedirectToAction("EditOffer", aranzman);
        }

        [HttpPost]
        public ActionResult RejectComment(string idTuriste, string smestajNaziv, string tekstKomentara, int id)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            var komentar = BazaPodataka.Komentari.FirstOrDefault(k => (k.IDTuriste == idTuriste) && (k.Tekst == tekstKomentara)
                    && (k.Smestaj.Naziv == smestajNaziv));
            if (komentar != null)
            {
                komentar.StatusKomentara = StatusKomentara.ODBIJEN;
                BazaPodataka.SacuvajKomentare();
            }
            return RedirectToAction("EditOffer", aranzman);
        }

        [HttpPost]
        public ActionResult EditAccomodation(string OriginalniNaziv, string Naziv, string TipSmestaja, int BrojZvezdica, bool? Bazen, bool? SpaCentar, bool? WiFi, bool? PrilagodjenoZaInv, int id)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return HttpNotFound();
            }
            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == OriginalniNaziv);
            if (smestaj == null)
            {
                return HttpNotFound();
            }

            aranzman = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return HttpNotFound();
            }
            var smestaj1 = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == OriginalniNaziv);
            if (smestaj1 == null)
            {
                return HttpNotFound();
            }

            if (string.IsNullOrWhiteSpace(Naziv) || string.IsNullOrWhiteSpace(TipSmestaja) || BrojZvezdica < 0 || BrojZvezdica > 5)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti pre nego izmenite smeštaj.";
                return View("EditOffer", aranzman);
            }

            smestaj.BrojZvezdica = BrojZvezdica;
            smestaj1.BrojZvezdica = BrojZvezdica;
            smestaj.SpaCentar = SpaCentar ?? false;
            smestaj1.SpaCentar = SpaCentar ?? false;
            smestaj.Naziv = Naziv;
            smestaj1.Naziv = Naziv;
            smestaj.WiFi = WiFi ?? false;
            smestaj1.WiFi = WiFi ?? false;
            smestaj.PrilagodjenoZaInv = PrilagodjenoZaInv ?? false;
            smestaj1.PrilagodjenoZaInv = PrilagodjenoZaInv ?? false;
            smestaj.Bazen = Bazen ?? false;
            smestaj1.Bazen = Bazen ?? false;
            smestaj.TipSmestaja = (TipSmestaja)Enum.Parse(typeof(TipSmestaja), TipSmestaja);
            smestaj1.TipSmestaja = (TipSmestaja)Enum.Parse(typeof(TipSmestaja), TipSmestaja);

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return RedirectToAction("EditOffer", aranzman);
        }

        [HttpPost]
        public ActionResult DeleteAccomodation(string OriginalniNaziv, int id)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return HttpNotFound();
            }
            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == OriginalniNaziv);
            if (smestaj == null)
            {
                return HttpNotFound();
            }

            var aranzman1 = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman1 == null)
            {
                return HttpNotFound();
            }
            var smestaj1 = aranzman1.Smestaji.FirstOrDefault(s => s.Naziv == OriginalniNaziv);
            if (smestaj1 == null)
            {
                return HttpNotFound();
            }

            bool imaAktivnuRezervaciju = false;
            foreach (var korisnik in BazaPodataka.Korisnici)
            {
                foreach (var rezervacija in korisnik.Rezervacije)
                {
                    if (rezervacija.Aranzman.Smestaji.Any(s => s.Naziv == OriginalniNaziv) && rezervacija.Status == Status.AKTIVNA)
                    {
                        imaAktivnuRezervaciju = true;
                        break;
                    }
                }
                if (imaAktivnuRezervaciju)
                {
                    break;
                }
            }

            if (imaAktivnuRezervaciju)
            {
                ViewBag.ErrorMessage = "Ne možete da izbrišete smeštaj koji je neko rezervisao.";
                return View("EditOffer", aranzman);
            }

            smestaj.Obrisan = true;
            smestaj1.Obrisan = true;

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return RedirectToAction("EditOffer", aranzman1);
        }

        [HttpPost]
        public ActionResult EditRoom(int id, Guid smId, string Naziv, decimal Cena, int BrGostiju, bool? Ljubimci)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return HttpNotFound();
            }

            if (Cena < 0 || BrGostiju < 0)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti pre nego izmenite smeštajnu jedinicu.";
                return View("EditOffer", aranzman);
            }

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == Naziv);
            if (smestaj == null)
            {
                return HttpNotFound();
            }

            var jedinica = smestaj.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == smId);
            if (jedinica == null)
            {
                return HttpNotFound();
            }

            var aranzman1 = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman1 == null)
            {
                return HttpNotFound();
            }
            var smestaj1 = aranzman1.Smestaji.FirstOrDefault(s => s.Naziv == Naziv);
            if (smestaj1 == null)
            {
                return HttpNotFound();
            }

            var jedinica1 = smestaj1.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == smId);
            if (jedinica1 == null)
            {
                return HttpNotFound();
            }

            jedinica.BrojGostiju = BrGostiju;
            jedinica1.BrojGostiju = BrGostiju;

            jedinica.KucniLjubimci = Ljubimci ?? false;
            jedinica1.KucniLjubimci = Ljubimci ?? false;

            jedinica.Cena = Cena;
            jedinica1.Cena = Cena;

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return RedirectToAction("EditOffer", aranzman1);
        }

        [HttpPost]
        public ActionResult DeleteRoom(int id, Guid smId, string Naziv)
        {
            var aranzman = BazaPodataka.UlogovaniKorisnik.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman == null)
            {
                return HttpNotFound();
            }

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Naziv == Naziv);
            if (smestaj == null)
            {
                return HttpNotFound();
            }

            var jedinica = smestaj.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == smId);
            if (jedinica == null)
            {
                return HttpNotFound();
            }

            var aranzman1 = BazaPodataka.Aranzmani.FirstOrDefault(a => a.Id == id);
            if (aranzman1 == null)
            {
                return HttpNotFound();
            }
            var smestaj1 = aranzman1.Smestaji.FirstOrDefault(s => s.Naziv == Naziv);
            if (smestaj1 == null)
            {
                return HttpNotFound();
            }

            var jedinica1 = smestaj1.ListaSmestJedinica.FirstOrDefault(sj => sj.IdJedinice == smId);
            if (jedinica1 == null)
            {
                return HttpNotFound();
            }

            jedinica.Obrisana = true;
            jedinica1.Obrisana = true;

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return RedirectToAction("EditOffer", aranzman1);
        }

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

            for (int i = 0; i < smestajneJedinice.Count - 1; i++)
            {
                if (smestajneJedinice[i].BrojGostiju < 0 || smestajneJedinice[i].BrojGostiju == null ||
                    smestajneJedinice[i].Cena < 0 || smestajneJedinice[i].Cena == null)
                {
                    ViewBag.ErrorMessage("Pre nego dodate novu smeštajnu jedinicu, svi podaci moraju biti uneti.");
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

            BazaPodataka.SacuvajAranzmane();
            BazaPodataka.SacuvajKorisnike();

            return RedirectToAction("EditOffer", aranzman1);
        }

        public ActionResult AddOfferForm()
        {
            return View("AddOffer");
        }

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

            if (string.IsNullOrWhiteSpace(Naziv) || string.IsNullOrWhiteSpace(Tip) || !Zvezdice.HasValue ||
                string.IsNullOrWhiteSpace(Bazen) || string.IsNullOrWhiteSpace(SpaCentar) ||
                string.IsNullOrWhiteSpace(WiFi) || string.IsNullOrWhiteSpace(Prilagodjeno) || Cena == null ||
                Cena.Count == 0 || Ljubimci == null || Ljubimci.Count == 0 || BrGostiju == null ||
                BrGostiju.Count == 0 || AccomodationImages == null || AccomodationImages.Count == 0)
            {
                ViewBag.ErrorMessage = "Svi podaci moraju biti uneti pre nego dodate smeštaj, kao i najmanje jedna smeštajna jedinica.";
                return View("AddOffer");
            }

            for (int i = 0; i < Cena.Count - 1; i++)
            {
                if (Cena[i] <= 0 || BrGostiju[i] <= 0 || string.IsNullOrWhiteSpace(Ljubimci[i]))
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
                putanjeSlika: new List<string>()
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

            return View("AllOffers");
        }
    }
}