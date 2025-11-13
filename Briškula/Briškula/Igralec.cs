using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Briškula
{
    public class Igralec
    {
        public string Ime { get; set; }
        public List<Karta> Roka { get; private set; }
        public List<Karta> Zmage { get; private set; }

        public Igralec(string ime)
        {
            Ime = ime;
            Roka = new List<Karta>();
            Zmage = new List<Karta>();
        }

        public void DodajKarto(Karta karta)
        {
            if (karta != null)
                Roka.Add(karta);
        }

        public Karta OdigrajKarto(int index)
        {
            if (index >= 0 && index < Roka.Count)
            {
                Karta karta = Roka[index];
                Roka.RemoveAt(index);
                return karta;
            }
            return null;
        }

        public int SkupneTocke()
        {
            int vsota = 0;
            foreach (var karta in Zmage)
                vsota += karta.Vrednost;
            return vsota;
        }
    }
}
