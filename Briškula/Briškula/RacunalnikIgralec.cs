using System;
using System.Collections.Generic;

namespace Briškula
{
    public class RacunalnikIgralec
    {
        private Random rnd = new Random(); // random generator

        // Izberi karto za trenutno potezo
        public Karta IzberiKarto(Igra igra, Karta igralceva)
        {
            // Če je računalnik prvi na vrsti → vrzi naključno karto
            if (igralceva == null)
            {
                int index = rnd.Next(igra.Racunalnik.Roka.Count);
                return igra.Racunalnik.Roka[index];
            }

            Karta racKarta = null;

            // 1️⃣ Poišči karto iste barve z višjo vrednostjo
            for (int i = 0; i < igra.Racunalnik.Roka.Count; i++)
            {
                if (igra.Racunalnik.Roka[i].Barva == igralceva.Barva &&
                    igra.Racunalnik.Roka[i].Vrednost > igralceva.Vrednost)
                {
                    if (racKarta == null || igra.Racunalnik.Roka[i].Vrednost > racKarta.Vrednost)
                        racKarta = igra.Racunalnik.Roka[i];
                }
            }

            // 2️⃣ Če ni iste barve ali močnejše karte → uporabi adut
            if (racKarta == null)
            {
                for (int i = 0; i < igra.Racunalnik.Roka.Count; i++)
                {
                    if (igra.Racunalnik.Roka[i].Barva == igra.Adut.Barva)
                    {
                        if (racKarta == null)
                            racKarta = igra.Racunalnik.Roka[i];
                        else
                        {
                            if (igralceva.Vrednost >= 10) // as ali 3
                            {
                                if (igra.Racunalnik.Roka[i].Vrednost > racKarta.Vrednost)
                                    racKarta = igra.Racunalnik.Roka[i];
                            }
                            else
                            {
                                if (igra.Racunalnik.Roka[i].Vrednost < racKarta.Vrednost)
                                    racKarta = igra.Racunalnik.Roka[i];
                            }
                        }
                    }
                }
            }

            // 3️⃣ Če še vedno ni izbrane karte → uporabi najmanjšo karto
            if (racKarta == null)
            {
                racKarta = igra.Racunalnik.Roka[0];
                for (int i = 1; i < igra.Racunalnik.Roka.Count; i++)
                {
                    if (igra.Racunalnik.Roka[i].Vrednost < racKarta.Vrednost)
                        racKarta = igra.Racunalnik.Roka[i];
                }
            }

            return racKarta;
        }
    }
}
