using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class Kerelem
    {
        public int Id { get; set; }
        public string Cim { get; set; }
        public string Tipus { get; set; }
        public string Allapot { get; set; }
        public int Osszeg { get; set; }
        public string Hatarido { get; set; }
        public string Leiras { get; set; }
        public bool OfoBeszedhet { get; set; }
        public string Osztalyok { get; set; }
        public string OsztalyIdk { get; set; }
        public string Tetelek { get; set; }
        public int Befizetve { get; set; }
        public int Fizetendo { get; set; }

        public int Szazalek => Fizetendo > 0 ? Befizetve * 100 / Fizetendo : 0;
        public string TipusNev => Tipus == "payment" ? "Fizetési" : Tipus == "order" ? "Rendelési" : "Kauciós";
        public string AllapotNev => Allapot == "draft" ? "Piszkozat" : Allapot == "open" ? "Nyitott" : Allapot == "closed" ? "Lezárt" : "Visszavont";
        public bool Lejart => Hatarido != null && (Allapot == "open" || Allapot == "closed") && DateTime.ParseExact(Hatarido, "yyyy. MM. dd.", CultureInfo.InvariantCulture) < DateTime.Today;
    }

}
