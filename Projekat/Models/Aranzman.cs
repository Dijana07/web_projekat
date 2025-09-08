using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Web;

public enum TipAranzmana { NOCENJE_SA_DORUCKOM, POLUPANSION, PUN_PANSION, ALL_INCLUSIVE, NAJAM_APARTMANA}

public enum TipPrevoza { AUTOBUS, AVION, AUTOBUS_AVION, INDIVIDUALAN, OSTALO}

namespace Projekat.Models
{
    public class Aranzman
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Naziv aranzmana nije dobro unet.")]
        public string Naziv { get; set; }
        public TipAranzmana TipAranzmana { get; set; }

        public TipPrevoza TipPrevoza { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Lokacija aranzmana nije dobro uneta.")]
        public string Lokacija { get; set; }

        [Required(ErrorMessage = "Datum pocetka aranzmana nije dobro unet.")]
        public DateTime DatumPocetka { get; set; }

        [Required(ErrorMessage = "Datum zavrsetka aranzmana nije dobro unet.")]
        public DateTime DatumZavrsetka { get; set; }

        [Required(ErrorMessage = "Maksimalan broj putnika nije dobro unet.")]
        public int? MaxBrojPutnika { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Opis aranzmana nije dobro unet.")]
        public string Opis { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Program aranzmana nije dobro unet.")]
        public string Program { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Putanja slike aranzmana nije dobro uneta.")]
        public string PutanjaPostera { get; set; }

        public List<Smestaj> Smestaji { get; set; } = new List<Smestaj>();

        public bool Obrisan {  get; set; }

        [JsonIgnore]
        public decimal MinCena
        {
            get
            {
                if (Smestaji != null && Smestaji.Any())
                {
                    return Smestaji
                        .Where(s => s.ListaSmestJedinica != null && s.ListaSmestJedinica.Any())
                        .SelectMany(s => s.ListaSmestJedinica) 
                        .Min(sj => sj.Cena ?? 0);          
                }

                return 0;
            }
        }

        
        public int Id { get; set; }

        public Aranzman(string naziv, TipAranzmana tipAranzmana, TipPrevoza tipPrevoza, string lokacija, DateTime datumPocetka, DateTime datumZavrsetka, int maxBrojPutnika, string opis, string program, string putanjaPostera, List<Smestaj> smestaji, bool obrisan, int id)
        {
            Naziv = naziv;
            TipAranzmana = tipAranzmana;
            TipPrevoza = tipPrevoza;
            Lokacija = lokacija;
            DatumPocetka = datumPocetka;
            DatumZavrsetka = datumZavrsetka;
            MaxBrojPutnika = maxBrojPutnika;
            Opis = opis;
            Program = program;
            PutanjaPostera = putanjaPostera;
            Smestaji = smestaji;
            Obrisan = obrisan;
            Id = id;
        }

        public Aranzman() { }

        public string GetTipPrevoza()
        {
            switch (TipPrevoza)
            {
                case (TipPrevoza.INDIVIDUALAN): return "individualan";
                case (TipPrevoza.AUTOBUS): return "autobus";
                case (TipPrevoza.AVION): return "avion";
                case (TipPrevoza.AUTOBUS_AVION): return "autobus i avion";
                case (TipPrevoza.OSTALO): return "ostalo";
                default: return "ostalo";
            }
        }

        public string GetTipAranzmana()
        {
            switch (TipAranzmana)
            {
                case (TipAranzmana.ALL_INCLUSIVE): return "all inclusive";
                case (TipAranzmana.NAJAM_APARTMANA): return "najam apartmana";
                case (TipAranzmana.NOCENJE_SA_DORUCKOM): return "noćenje sa doručkom";
                case (TipAranzmana.PUN_PANSION): return "pun pansion";
                case (TipAranzmana.POLUPANSION): return "polupansion";
                default: return "najam apartmana";
            }
        }
    }
}