using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class BizonylatSor
    {
        public int Id { get; set; }
        public string Szam { get; set; }
        public string Datum { get; set; }
        public string Diak { get; set; }
        public string Kod { get; set; }
        public string Osztaly { get; set; }
        public int Keszpenz { get; set; }
        public int Utalas { get; set; }
        public string Forras { get; set; }
        public string Megjegyzes { get; set; }
        public bool Sztornozott { get; set; }
        public string SztornoOka { get; set; }
        public string Rogzitette { get; set; }

        public int Osszeg => Keszpenz + Utalas;
        public string ForrasNev => Sztornozott ? "Sztornó" : Forras == "handover" ? "Ofői leadás" : "Pénztár";
    }
}
