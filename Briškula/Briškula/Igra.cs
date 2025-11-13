using Briškula.Briskula;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Briškula
{
    public class Igra
    {
        public Igralec Igralec { get; private set; }
        public Igralec Racunalnik { get; private set; }
        public KupKart Kup { get; private set; }
        public Karta Adut { get; private set; }

        public bool IgralecNaVrsti { get; set; } = true;

        public List<Karta> NaMizi { get; private set; }

        public Igra(string imeIgralca)
        {
            Kup = new KupKart();
            Igralec = new Igralec(imeIgralca);
            Racunalnik = new Igralec("Računalnik");
            NaMizi = new List<Karta>();

            for (int i = 0; i < 3; i++)
            {
                Igralec.DodajKarto(Kup.VzemiKarto());
                Racunalnik.DodajKarto(Kup.VzemiKarto());
            }

            Adut = Kup.Adut;

            IgralecNaVrsti = true;
        }

        public void NovaRunda()
        {
            if (Igralec.Roka.Count < 3 && Kup.PreostaleKarte > 0)
                Igralec.DodajKarto(Kup.VzemiKarto());

            if (Racunalnik.Roka.Count < 3 && Kup.PreostaleKarte > 0)
                Racunalnik.DodajKarto(Kup.VzemiKarto());
        }

        public int Zmagovalec(Karta karta1, Karta karta2)
        {
            // preprosta logika: če sta iste barve, zmaga višja vrednost
            if (karta1.Barva == karta2.Barva)
                return karta1.Vrednost >= karta2.Vrednost ? 1 : 2;

            // če druga ni adut, prva zmaga
            if (karta2.Barva != Adut.Barva)
                return 1;
            else
                return 2;

        }

        public void DodeliZmago(int zmagovalec)
        {
            if (zmagovalec == 1)
                Igralec.Zmage.AddRange(NaMizi);
            else
                Racunalnik.Zmage.AddRange(NaMizi);

            NaMizi.Clear();
            NovaRunda();

            // Nastavi naslednjo potezo glede na zmagovalca
            IgralecNaVrsti = (zmagovalec == 1);
        }
        public void NastaviKdoJeNaVrstiPoZmagi(int zmagovalec)
        {
            if (zmagovalec == 1)
                IgralecNaVrsti = true;
            else
                IgralecNaVrsti = false;
        }



        public bool JeKonec() =>
            Igralec.Roka.Count == 0 && Racunalnik.Roka.Count == 0 && Kup.PreostaleKarte == 0;

        public string KdoJeNaVrsti() => IgralecNaVrsti ? Igralec.Ime : Racunalnik.Ime;

    }
}
