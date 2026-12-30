using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class NapiForgalom
    {
        public List<NapiBizonylat> Bizonylatok { get; set; }
        public int PenztarKeszpenz { get; set; }
        public int PenztarUtalas { get; set; }
        public int LeadasKeszpenz { get; set; }
        public int Darab { get; set; }
        public int SztornoDarab { get; set; }
        public NapiZaras Zaras { get; set; }
        public bool Jovobeli { get; set; }

        public int Keszpenz => PenztarKeszpenz + LeadasKeszpenz;
    }
}
