using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.Services
{
    public static class Segedek
    {
        private static string[] cimek = { "dr", "prof", "ifj", "id", "özv", "phd", "dipl" };

        public static string Monogram(string nev)
        {
            string eredmeny = "";
            foreach (string resz in nev.Split(' '))
            {
                string tiszta = resz.Trim('.', ',').ToLower();
                if (tiszta == "" || Array.IndexOf(cimek, tiszta) >= 0)
                {
                    continue;
                }
                if (eredmeny.Length < 2)
                {
                    eredmeny += char.ToUpper(resz[0]);
                }
            }
            return eredmeny;
        }
    }
}
