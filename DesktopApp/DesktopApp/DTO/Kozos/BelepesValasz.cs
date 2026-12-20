using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class BelepesValasz
    {
        public string Token { get; set; }
        public Felhasznalo User { get; set; }
        public Intezmeny Institution { get; set; }
        public string SchoolYear { get; set; }
    }
}
