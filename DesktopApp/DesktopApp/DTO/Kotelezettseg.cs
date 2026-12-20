using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class Kotelezettseg
    {
        public int Id { get; set; }
        public string Nev { get; set; }
        public string Osztaly { get; set; }
        public int Osszeg { get; set; }
        public int Kedvezmeny { get; set; }
        public string Indoklas { get; set; }
        public int Befizetve { get; set; }
        public int Ofonel { get; set; }
        public string Statusz { get; set; }
        public string Visszaadva { get; set; }

        public int Fizetendo => Statusz == "waived" || Statusz == "cancelled" ? 0 : Osszeg - Kedvezmeny;
        public int Visszajar => Statusz == "cancelled" && Visszaadva == null ? Befizetve + Ofonel : 0;

        public string StatuszNev => Statusz == "open" ? "Nyitott"
            : Statusz == "with_teacher" ? "Ofőnél"
            : Statusz == "partial" ? "Részben fizetett"
            : Statusz == "paid" ? "Fizetett"
            : Statusz == "waived" ? "Elengedve"
            : Befizetve + Ofonel == 0 ? "Visszavonva"
            : Visszaadva == null ? "Visszajár" : "Visszaadva";
    }
}
