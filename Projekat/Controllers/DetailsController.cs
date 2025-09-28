using Projekat.Models;
using Projekat.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Projekat.Controllers
{

    //Kontroler koji sluzi za detaljan prikaz aranzmana, kao i za njegovu rezervaciju       

    public class DetailsController : Controller
    {
        // Vraca detaljan prikaz aranzmana sa ID-em {id}
        [HttpGet]
        public ActionResult Index(int id)
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            var aranzman = aranzmani.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
                return HttpNotFound();

            BazaPodataka.RezultatPretrageSmestaji = aranzman.Smestaji;

            return View("Details", aranzman);
        }

        // Filtrira smestaje u zavisnosti od unesenih parametara, ali i smestajnih jedinica u okviru tih smestaja
        // takodje, koristi se i za sortiranje smestaja, i smestajnih jedinica
        [HttpGet]
        public ActionResult FilterSmestaja(string NazivSmestaja, string TipSmestaja, string Bazen, string Spa, string WiFi, string Prilagodjeno, string SortiranjeSmestaja, string DonjaGranica, string GornjaGranica, string MinCena, string MaxCena, string KucniLjubimci, string SortiranjeJedinica, int id)
        {
            List<Aranzman> aranzmani = BazaPodataka.Aranzmani;
            aranzmani = aranzmani.Where(a => a.Obrisan == false).ToList();
            var aranzman = aranzmani.FirstOrDefault(a => a.Id == id);
            var smestaji = aranzman.Smestaji.Where(s => s.Obrisan == false);
            smestaji = smestaji.AsQueryable();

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
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica.Where(sj => sj.Obrisana == false).ToList())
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
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica.Where(sj => sj.Obrisana == false).ToList())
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
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica.Where(sj => sj.Obrisana == false).ToList())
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
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica.Where(sj => sj.Obrisana == false).ToList())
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
                    foreach (SmestajnaJedinica sj in s.ListaSmestJedinica.Where(sj => sj.Obrisana == false).ToList())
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

            return View("Details", aranzman);
        }

    }
}