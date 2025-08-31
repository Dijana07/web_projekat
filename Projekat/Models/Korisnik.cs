using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

public enum Uloga { ADMINISTRATOR, MENADZER, TURISTA}

namespace Projekat.Models
{
    public class Korisnik
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Korisnicko ime nije dobro uneto.")]
        public string KorisnickoIme { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Lozinka nije dobro uneta.")]
        public string Lozinka { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Ime nije dobro uneto.")]
        public string Ime {  get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Prezime nije dobro uneto.")]
        public string Prezime { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Pol nije dobro unet.")]
        public string Pol {  get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Email nije dobro unet.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Datum rodjenja nije dobro unet.")]
        public DateTime? DatumRodjenja {  get; set; }
        public Uloga Uloga { get; set; }
        public List<Rezervacija> Rezervacije { get; set;} = new List<Rezervacija>();
        public List<Aranzman> Aranzmani { get; set; } = new List<Aranzman>();
    }
}