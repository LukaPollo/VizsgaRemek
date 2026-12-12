using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            string eredmeny = "";
            foreach (string resz in Nev.Split(' '))
            {
                if (resz.Length > 0 && eredmeny.Length < 2)
                {
                    eredmeny += char.ToUpper(resz[0]);
                }
            }
            return eredmeny;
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
