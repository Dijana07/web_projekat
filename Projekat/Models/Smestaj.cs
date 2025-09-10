using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

public enum TipSmestaja { HOTEL, MOTEL, VILA}

namespace Projekat.Models
{
    public class Smestaj
    {
        public TipSmestaja TipSmestaja { get; set; } = TipSmestaja.HOTEL;

        [Required(AllowEmptyStrings = false, ErrorMessage = "Naziv smestaja nije dobro unet.")]
        public string Naziv {  get; set; }

        [Required(ErrorMessage = "Broj zvezdica nije dobro unet.")]
        public int? BrojZvezdica { get; set; }

        public bool Bazen {  get; set; }

        public bool SpaCentar {  get; set; }

        public bool PrilagodjenoZaInv { get; set; }

        public bool WiFi { get; set; }

        public List<SmestajnaJedinica> ListaSmestJedinica { get; set; } = new List<SmestajnaJedinica> {};

        public bool Obrisan {  get; set; }

        public List<string> PutanjeSlika { get; set; }


        public Smestaj(TipSmestaja tipSmestaja, string naziv, int brojZvezdica, bool bazen, bool spaCentar, bool prilagodjenoZaInv, bool wiFi, List<SmestajnaJedinica> listaSmestJedinica, bool obrisan, List<string> putanjeSlika)
        {
            TipSmestaja = tipSmestaja;
            Naziv = naziv;
            BrojZvezdica = brojZvezdica;
            Bazen = bazen;
            SpaCentar = spaCentar;
            PrilagodjenoZaInv = prilagodjenoZaInv;
            WiFi = wiFi;
            ListaSmestJedinica = listaSmestJedinica;
            Obrisan = obrisan;
            PutanjeSlika = putanjeSlika;
        }

        public Smestaj() { }

        public int BrSlobodnihJedinica()
        {
            return  (ListaSmestJedinica.Where(a => a.Zauzeta == false)).Count();
        }

        public string GetTipSmestaja()
        {
            switch (TipSmestaja)
            {
                case (TipSmestaja.VILA): return "Vila";
                case (TipSmestaja.HOTEL): return "Hotel";
                case (TipSmestaja.MOTEL): return "Motel";
                default: return "Motel";
            }
        }
    }
}