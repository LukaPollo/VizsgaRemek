using DesktopApp.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopApp.Services
{
    public static class Munkamenet
    {
        public static string Token { get; private set; }
        public static Felhasznalo Felhasznalo { get; private set; }
        public static Intezmeny Intezmeny { get; private set; }
        public static string Tanev { get; private set; }

        public static void Belepes(BelepesValasz valasz)
        {
            Token = valasz.Token;
            Felhasznalo = valasz.User;
            Intezmeny = valasz.Institution;
            Tanev = valasz.SchoolYear;
            ApiKliens.TokenBeallitasa(valasz.Token);
        }

        public static void Kilepes()
        {
            Token = null;
            Felhasznalo = null;
            Intezmeny = null;
            Tanev = null;
            ApiKliens.TokenBeallitasa(null);
        }
    }
}
