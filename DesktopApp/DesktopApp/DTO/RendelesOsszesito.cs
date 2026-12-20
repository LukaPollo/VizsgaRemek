using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class RendelesOsszesito
    {
        public string Osztaly { get; set; }
        public int TermekId { get; set; }
        public int ValtozatId { get; set; }
        public int Db { get; set; }

        public string Kulcs => TermekId + "-" + ValtozatId;
    }
}
