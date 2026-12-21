using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class NyitottTetel
    {
        public int Id { get; set; }
        public string Cim { get; set; }
        public string Tipus { get; set; }
        public int Fizetendo { get; set; }
        public int Befizetve { get; set; }
        public int Hatralek { get; set; }
        public int Ofonel { get; set; }
        public string Hatarido { get; set; }

        public string TipusNev => Tipus == "payment" ? "Fizetési" : Tipus == "order" ? "Rendelés" : "Kaució";
        public bool Lejart => Hatarido != null && DateTime.ParseExact(Hatarido, "yyyy. MM. dd.", CultureInfo.InvariantCulture) < DateTime.Today;
    }
}
