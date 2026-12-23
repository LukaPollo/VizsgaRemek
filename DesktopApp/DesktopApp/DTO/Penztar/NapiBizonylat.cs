using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class NapiBizonylat
    {
        public int Id { get; set; }
        public string Szam { get; set; }
        public string Ido { get; set; }
        public string Diak { get; set; }
        public int Keszpenz { get; set; }
        public int Utalas { get; set; }
        public string Forras { get; set; }
        public bool Sztornozott { get; set; }

        public string ForrasNev => Sztornozott ? "Sztornó" : Forras == "handover" ? "Ofői leadás" : "Pénztár";
    }
}
