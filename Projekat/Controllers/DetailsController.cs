using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using WebGrease.Css.Extensions;

namespace Projekat.Controllers
{
    public class DetailsController : Controller
    {
        // GET: Details
        public ActionResult Index(int id)
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            var aranzman = aranzmani.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
                return HttpNotFound();

            BazaPodataka.RezultatPretrageSmestaji = aranzman.Smestaji;

            return View("Details", aranzman);
        }

        // GET: Details/FilterSmestaja
        public ActionResult FilterSmestaja(string NazivSmestaja, string TipSmestaja, string Bazen, string Spa, string WiFi, string Prilagodjeno, string SortiranjeSmestaja, string DonjaGranica, string GornjaGranica, string MinCena, string MaxCena, string KucniLjubimci, string SortiranjeJedinica, int id)
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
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

                foreach(Smestaj s in smestaji)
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

            switch (SortiranjeJedinica) {
                case "cena_rastuce":
                    {
                        foreach(var s in smestaji)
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

            return View("Details", aranzman);
        }

        public ActionResult AllOffers()
        {
            BazaPodataka.RezultatPretrageAranzmani = BazaPodataka.UlogovaniKorisnik.Aranzmani;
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

            var postojeciAranzman = BazaPodataka.Aranzmani.Find(a => a.Id == id);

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

            var index = BazaPodataka.Aranzmani.IndexOf(postojeciAranzman);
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
    }
}