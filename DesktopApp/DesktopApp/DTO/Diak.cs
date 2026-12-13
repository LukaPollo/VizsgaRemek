using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesktopApp.Services;

namespace DesktopApp.DTO
{
    public class Diak
    {
        public string Nev { get; set; }
        public string Osztaly { get; set; }
        public string Kod { get; set; }
        public string Ofo { get; set; }

        public string Monogram()
        {
            return Segedek.Monogram(Nev);
        }

        public override string ToString()
        {
            return Nev + "  ·  " + Osztaly + "  ·  " + Ofo + "  ·  " + Kod;
        }

        public int Id { get; set; }
        public int OsztalyId { get; set; }
        public string OmAzonosito { get; set; }
        public string Email { get; set; }      
        public int Hatralek { get; set; }
        public string Statusz { get; set; }
        public string Fiok { get; set; }

        public bool Aktiv
        {
            get { return Statusz == "active"; }
        }
    }
}
