using System;
using System.ComponentModel.DataAnnotations;

public enum Status { AKTIVNA, OTKAZANA }

namespace Projekat.Models
{
    public class Rezervacija
    {
        public Guid IDRezervacije { get; set; }

        public string KITuriste { get; set; }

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