using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class KerelemTetel
    {
        public int TermekId { get; set; }
        public string Nev { get; set; }
        public int Ar { get; set; }
        public int MaxDb { get; set; }
        public List<Valtozat> Valtozatok { get; set; } = new List<Valtozat>();
    }
}
