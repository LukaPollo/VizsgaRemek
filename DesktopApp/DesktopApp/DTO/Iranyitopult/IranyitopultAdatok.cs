using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class IranyitopultAdatok
    {
        public int MaiOsszeg { get; set; }
        public int MaiDb { get; set; }
        public int NyitottKerelmek { get; set; }
        public int HamarosanLejar { get; set; }
        public int Hatralek { get; set; }
        public int HatralekDiakok { get; set; }
        public int Kassza { get; set; }
        public bool MaLezarva { get; set; }
        public int KiadasDb { get; set; }
        public List<string> KiadasTargyak { get; set; }
        public List<HataridoSor> Hataridok { get; set; }
        public List<NapiBefizetes> Napok { get; set; }
        public List<Esemeny> Esemenyek { get; set; }
    }
}
