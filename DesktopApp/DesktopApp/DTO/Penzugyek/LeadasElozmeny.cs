using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class LeadasElozmeny
    {
        public int Id { get; set; }
        public string Leadva { get; set; }
        public string Osztaly { get; set; }
        public string Tanar { get; set; }
        public int Vart { get; set; }
        public int? Szamolt { get; set; }
        public string Allapot { get; set; }
        public string Megjegyzes { get; set; }
        public string Ok { get; set; }
        public string Atvette { get; set; }
        public string Atveve { get; set; }

        public string AllapotNev => Allapot == "accepted" ? "Átvéve" : Allapot == "accepted_with_difference" ? "Eltéréssel" : Allapot == "rejected" ? "Visszadobva" : "Átvételre vár";
    }
}
