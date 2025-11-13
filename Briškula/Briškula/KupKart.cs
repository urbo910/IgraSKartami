using System;
using System.Collections.Generic;

namespace Briškula.Briskula
{
    public class KupKart
    {
        private List<Karta> karte;
        private Random rnd = new Random();

        public KupKart()
        {
            karte = new List<Karta>();
            NapolniKup();
            Premešaj();
        }

        private void NapolniKup()
        {
            string[] nazivi = { "As", "Kralj", "Kaval", "Pob", "7", "6", "5", "4", "3", "2" };
            int[] vrednosti = { 11, 4, 3, 2, 0, 0, 0, 0, 10, 0 };

            foreach (Barva barva in Enum.GetValues(typeof(Barva)))
            {
                for (int i = 0; i < nazivi.Length; i++)
                {
                    string slika = $@"C:\Users\Urban\Downloads\Briškula\Briškula\SlikeKart\{nazivi[i]}_{barva.ToString().ToLower()}.png";
                    karte.Add(new Karta(nazivi[i], barva, vrednosti[i], slika));
                }
            }
        }

        public void Premešaj()
        {
            for (int i = karte.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var temp = karte[i];
                karte[i] = karte[j];
                karte[j] = temp;
            }
        }

        public Karta VzemiKarto()
        {
            if (karte.Count == 0) return null;
            Karta karta = karte[0];
            karte.RemoveAt(0);
            return karta;
        }

        public Karta ZadnjaKarta()
        {
            if (karte.Count == 0) return null;
            Karta karta = karte[karte.Count - 1];
            karte.RemoveAt(karte.Count - 1);
            return karta;
        }

        public Karta Adut => karte.Count > 0 ? karte[karte.Count - 1] : null;

        public int PreostaleKarte => karte.Count;
    }
}