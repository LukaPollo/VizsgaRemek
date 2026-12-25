using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class ZarasSor
    {
        public string Nap { get; set; }
        public int Vart { get; set; }
        public int Szamolt { get; set; }
        public string Megjegyzes { get; set; }
        public string Lezarta { get; set; }
        public string Ido { get; set; }

        public int Elteres => Szamolt - Vart;
    }
}
