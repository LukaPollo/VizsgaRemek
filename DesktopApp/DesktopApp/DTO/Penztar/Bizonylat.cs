using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class Bizonylat
    {
        public int Id { get; set; }
        public string Szam { get; set; }
        public string Datum { get; set; }
        public int Keszpenz { get; set; }
        public int Utalas { get; set; }
        public string Megjegyzes { get; set; }
        public string Forras { get; set; }
        public int? LeadasId { get; set; }
        public string Sztornozva { get; set; }
        public string SztornoOka { get; set; }
        public string Diak { get; set; }
        public string Kod { get; set; }
        public string Osztaly { get; set; }
        public string Rogzitette { get; set; }
        public string Iskola { get; set; }
        public string Alapitvany { get; set; }
        public string Cim { get; set; }
        public string Adoszam { get; set; }
        public List<BizonylatTetel> Tetelek { get; set; }

        public int Osszeg => Keszpenz + Utalas;
    }

    public class BizonylatTetel
    {
        public string Cim { get; set; }
        public int Keszpenz { get; set; }
        public int Utalas { get; set; }
    }
}
