using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

public enum Status { AKTIVNA, OTKAZANA}

namespace Projekat.Models
{
    public class Rezervacija
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "ID rezervacije nije dobro unet.")]
        public Guid IDRezervacije {  get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Korisnicko ime turiste nije dobro unet0.")]
        public string KITuriste {  get; set; }

        public Status Status { get; set; } = Status.AKTIVNA;

        public Aranzman Aranzman { get; set; } = new Aranzman();

        public SmestajnaJedinica SmestajnaJedinica { get; set; } = new SmestajnaJedinica();

        public Rezervacija(string kITuriste, Status status, Aranzman aranzman, SmestajnaJedinica smestajnaJedinica)
        {
            IDRezervacije = Guid.NewGuid();
            KITuriste = kITuriste;
            Status = status;
            Aranzman = aranzman;
            SmestajnaJedinica = smestajnaJedinica;
        }

        public Rezervacija() { }
    }
}