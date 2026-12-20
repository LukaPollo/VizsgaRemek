using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class Osztaly
    {
        public int Id { get; set; }
        public string Nev { get; set; }
        public int Evfolyam { get; set; }
        public string Ofo { get; set; }
        public string Helyettes { get; set; }
        public int Letszam { get; set; }
        public int OfoId { get; set; }
        public int HelyettesId { get; set; }

        public override string ToString()
        {
            return Nev;
        }
    }
}
