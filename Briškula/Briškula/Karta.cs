using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Briškula
{
    public enum Barva { Kopa, Špada, Bašton, Dinar }

    public class Karta
    {
        public string Naziv { get; set; }
        public Barva Barva { get; set; }
        public int Vrednost { get; set; }
        public string SlikaPot { get; set; }

        public Karta(string naziv, Barva barva, int vrednost, string slikaPot)
        {
            Naziv = naziv;
            Barva = barva;
            Vrednost = vrednost;
            SlikaPot = slikaPot;
        }

        public override string ToString()
        {
            return $"{Naziv} {Barva}";
        }
    }
}
