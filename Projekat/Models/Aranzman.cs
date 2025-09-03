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
        public DateTime? DatumPocetka { get; set; }

        [Required(ErrorMessage = "Datum zavrsetka aranzmana nije dobro unet.")]
        public DateTime? DatumZavrsetka { get; set; }

        [Required(ErrorMessage = "Maksimalan broj putnika nije dobro unet.")]
        public int? MaxBrojPutnika { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Opis aranzmana nije dobro unet.")]
        public string Opis { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Program aranzmana nije dobro unet.")]
        public string Program { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Putanja slike aranzmana nije dobro uneta.")]
        public string PutanjaPostera { get; set; }

        public Smestaj Smestaj { get; set; } = new Smestaj();

        public bool Obrisan {  get; set; }

        [JsonIgnore]
        public decimal MinCena
        {
            get
            {
                if (Smestaj != null && Smestaj.ListaSmestJedinica != null && Smestaj.ListaSmestJedinica.Any())
                    return Smestaj.ListaSmestJedinica.Min(sj => sj.Cena) ?? 0;

                return 0;
            }
        }

        public Aranzman(string naziv, TipAranzmana tipAranzmana, TipPrevoza tipPrevoza, string lokacija, DateTime datumPocetka, DateTime datumZavrsetka, int maxBrojPutnika, string opis, string program, string putanjaPostera, Smestaj smestaj, bool obrisan)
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
            Smestaj = smestaj;
            Obrisan = obrisan;
        }

        public Aranzman() { }
    }
}