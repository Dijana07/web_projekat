using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Projekat.Models
{
    public class SmestajnaJedinicaDTO
    {
        public SmestajnaJedinicaDTO(){}

        public Guid SmestajnaJedinicaId { get; set; }
        public string SmestajNaziv { get; set; }
        public decimal Cena { get; set; }
        public int BrojGostiju { get; set; }
        public bool Ljubimci { get; set; }
    }
}