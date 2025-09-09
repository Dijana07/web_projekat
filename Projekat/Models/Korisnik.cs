using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

public enum Uloga { ADMIN, MENADZER, TURISTA}

namespace Projekat.Models
{
    public class Korisnik
    {
        public string KorisnickoIme { get; set; }

        public string Lozinka { get; set; }

        public string Ime {  get; set; }

        public string Prezime { get; set; }

        public string Pol {  get; set; }

        public string Email { get; set; }

        public DateTime DatumRodjenja {  get; set; }
        public Uloga Uloga { get; set; }
        public List<Rezervacija> Rezervacije { get; set;} = new List<Rezervacija>();
        public List<Aranzman> Aranzmani { get; set; } = new List<Aranzman>();

        public Korisnik(string korisnickoIme, string lozinka, string ime, string prezime, string pol, string email, DateTime datumRodjenja, Uloga uloga, List<Rezervacija> rezervacije, List<Aranzman> aranzmani)
        {
            KorisnickoIme = korisnickoIme;
            Lozinka = lozinka;
            Ime = ime;
            Prezime = prezime;
            Pol = pol;
            Email = email;
            DatumRodjenja = datumRodjenja;
            Uloga = uloga;
            Rezervacije = rezervacije;
            Aranzmani = aranzmani;
        }

        public Korisnik() { }
    }
}