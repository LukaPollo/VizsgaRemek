using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.DTO
{
    public class Termek
    {
        public int Id { get; set; }
        public string Nev { get; set; }
        public string Kategoria { get; set; }
        public int Alapar { get; set; }
        public bool Visszaadando { get; set; }
        public int Kaucio { get; set; }
        public bool Aktiv { get; set; }
        public List<Valtozat> Valtozatok { get; set; } = new List<Valtozat>();

        public string ValtozatokSzoveg => Valtozatok.Count == 0 ? "–" : string.Join(", ", Valtozatok.Select(v => v.Nev));
    }
}
