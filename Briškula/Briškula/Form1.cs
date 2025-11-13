using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Briškula
{
    public partial class Form1 : Form
    {
        private Igra igra;
        private RacunalnikIgralec racAI;
        private PictureBox[] igralecKarte;
        private PictureBox[] racunalnikKarte;
        private PictureBox[] mizaKarte;
        private PictureBox adutKarta;
        private Label[] lblIgralec;
        private int izbranaKartaIndex = -1;

        public Form1()
        {
            InitializeComponent();
            racAI = new RacunalnikIgralec();
            PrikaziZacetniEkran();
        }

        private void PrikaziZacetniEkran()
        {
            btnNovaIgra.Visible = true;
            btnVrzi.Visible = false;

            picIgralec1.Visible = picIgralec2.Visible = picIgralec3.Visible = false;
            picRac1.Visible = picRac2.Visible = picRac3.Visible = false;
            picMiza1.Visible = picMiza2.Visible = false;
            pictAdut.Visible = false;

            lblTvojeTocke.Visible = false;
            lblRacTocke.Visible = false;
            lblIgralecc.Visible = false;
            lblMiza.Visible = false;
            lblAdut.Visible = false;
            lblNaVrsti.Visible = false;
            lblRačunalnik.Visible = false;

            lblKartaMiza1.Visible = lblKartaMiza2.Visible = false;
            lblIgralec1.Visible = lblIgralec2.Visible = lblIgralec3.Visible = false;
        }

        private void PokaziIgro()
        {
            btnNovaIgra.Visible = false;
            btnVrzi.Visible = true;

            picIgralec1.Visible = picIgralec2.Visible = picIgralec3.Visible = true;
            picRac1.Visible = picRac2.Visible = picRac3.Visible = true;
            picMiza1.Visible = picMiza2.Visible = true;
            pictAdut.Visible = true;

            lblTvojeTocke.Visible = true;
            lblRacTocke.Visible = true;
            lblIgralecc.Visible = true;
            lblMiza.Visible = true;
            lblAdut.Visible = true;
            lblNaVrsti.Visible = true;
            lblRačunalnik.Visible = true;

            lblKartaMiza1.Visible = lblKartaMiza2.Visible = true;
            lblIgralec1.Visible = lblIgralec2.Visible = lblIgralec3.Visible = true;
        }

        private async void PripraviIgro()
        {
            igra = new Igra("Igralec");

            igralecKarte = new PictureBox[] { picIgralec1, picIgralec2, picIgralec3 };
            racunalnikKarte = new PictureBox[] { picRac1, picRac2, picRac3 };
            mizaKarte = new PictureBox[] { picMiza1, picMiza2 };
            adutKarta = pictAdut;
            lblIgralec = new Label[] { lblIgralec1, lblIgralec2, lblIgralec3 };

            foreach (var pb in igralecKarte)
            {
                pb.Click -= IgralecKarta_Click;
                pb.Click += IgralecKarta_Click;
                pb.BorderStyle = BorderStyle.None;
            }

            izbranaKartaIndex = -1;

            PokaziIgro();
            OsveziZaslon();

            // Če računalnik začne, naj takoj odigra
            if (!igra.IgralecNaVrsti)
            {
                await Task.Delay(500);
                await IgrajRacunalnika();
            }
        }

        private void OsveziZaslon()
        {
            // Igralčeve karte
            for (int i = 0; i < igralecKarte.Length; i++)
            {
                if (i < igra.Igralec.Roka.Count)
                {
                    var karta = igra.Igralec.Roka[i];
                    using (var temp = Image.FromFile(karta.SlikaPot))
                        igralecKarte[i].Image = (Image)temp.Clone();
                    lblIgralec[i].Text = karta.ToString();
                }
                else
                {
                    igralecKarte[i].Image = null;
                    lblIgralec[i].Text = "";
                }
                igralecKarte[i].BorderStyle = BorderStyle.None;
            }

            // Računalnikove karte (vedno zadnja slika, da ne vidiš)
            for (int i = 0; i < racunalnikKarte.Length; i++)
            {
                if (i < igra.Racunalnik.Roka.Count)
                {
                    using (var temp = Image.FromFile(@"C:\Users\Urban\Downloads\Briškula\Briškula\SlikeKart\Karta_zadaj.png"))
                        racunalnikKarte[i].Image = (Image)temp.Clone();
                }
                else
                {
                    racunalnikKarte[i].Image = null;
                }
            }

            // Adut
            if (igra.Adut != null)
                using (var temp = Image.FromFile(igra.Adut.SlikaPot))
                    adutKarta.Image = (Image)temp.Clone();

            lblTvojeTocke.Text = igra.Igralec.SkupneTocke().ToString();
            lblRacTocke.Text = igra.Racunalnik.SkupneTocke().ToString();

            lblKartaMiza1.Text = igra.NaMizi.Count > 0 ? igra.NaMizi[0].ToString() : "";
            lblKartaMiza2.Text = igra.NaMizi.Count > 1 ? igra.NaMizi[1].ToString() : "";

            lblNaVrsti.Text = $"Na vrsti: {igra.KdoJeNaVrsti()}";
        }

        private void IgralecKarta_Click(object sender, EventArgs e)
        {
            if (!igra.IgralecNaVrsti) return;

            var pb = sender as PictureBox;
            izbranaKartaIndex = Array.IndexOf(igralecKarte, pb);

            for (int i = 0; i < igralecKarte.Length; i++)
                igralecKarte[i].BorderStyle = (i == izbranaKartaIndex) ? BorderStyle.Fixed3D : BorderStyle.None;
        }

        private async void btnNovaIgra_Click_1(object sender, EventArgs e)
        {
            PripraviIgro();
        }

        private async void btnVrzi_Click_1(object sender, EventArgs e)
        {
            if (!igra.IgralecNaVrsti || igra.JeKonec()) return;

            if (izbranaKartaIndex == -1 || izbranaKartaIndex >= igra.Igralec.Roka.Count)
            {
                MessageBox.Show("Izberi karto, ki jo želiš vreči.");
                return;
            }

            // Igralec odigra karto
            var igralcevaKarta = igra.Igralec.OdigrajKarto(izbranaKartaIndex);
            igra.NaMizi.Add(igralcevaKarta);

            using (var temp = Image.FromFile(igralcevaKarta.SlikaPot))
                mizaKarte[0].Image = (Image)temp.Clone();

            igra.IgralecNaVrsti = false;
            OsveziZaslon();
            await Task.Delay(500);


            // Računalnik odigra, če ni konec
            if (!igra.IgralecNaVrsti && !igra.JeKonec())
                await IgrajRacunalnika();

            izbranaKartaIndex = -1;
        }

        private async Task IgrajRacunalnika()
        {
            if (igra.JeKonec()) return;

            lblNaVrsti.Text = $"Na vrsti: {igra.KdoJeNaVrsti()}";
            await Task.Delay(500);

            // Računalnik izbere karto
            var racKarta = racAI.IzberiKarto(igra, igra.NaMizi.Count > 0 ? igra.NaMizi[0] : null);
            var odigranaKarta = igra.Racunalnik.OdigrajKarto(igra.Racunalnik.Roka.IndexOf(racKarta));
            igra.NaMizi.Add(odigranaKarta);

            using (var temp = Image.FromFile(odigranaKarta.SlikaPot))
                mizaKarte[1].Image = (Image)temp.Clone();

            OsveziZaslon();
            await Task.Delay(500);

            // Če je štih končan, določimo zmagovalca
            if (igra.NaMizi.Count == 2)
            {
                int zmagovalec = igra.Zmagovalec(igra.NaMizi[0], igra.NaMizi[1]);
                igra.DodeliZmago(zmagovalec);

                foreach (var pb in mizaKarte)
                {
                    if (pb.Image != null)
                    {
                        pb.Image.Dispose();
                        pb.Image = null;
                    }
                }
                igra.NaMizi.Clear();

                NastaviNaslednjoPotezo(zmagovalec);
                OsveziZaslon();
            }

            // Po potezi računalnika: če je zdaj igralec na vrsti, čaka na klik
            // Če je računalnik spet na vrsti (če je zmagal štih), odigra naslednjo karto
            if (!igra.IgralecNaVrsti && !igra.JeKonec())
                await IgrajRacunalnika();
            KonecIgre();
        }   


        private void KonecIgre()
        {
            int tIgralec = igra.Igralec.SkupneTocke();
            int tRac = igra.Racunalnik.SkupneTocke();

            string rezultat = tIgralec > tRac ? "Zmagal si!" :
                               tIgralec < tRac ? "Računalnik je zmagal!" : "Neodločeno!";

            MessageBox.Show($"KONEC IGRE!\n\nTvoje točke: {tIgralec}\nRačunalnikove: {tRac}\n\n{rezultat}");
            PrikaziZacetniEkran();
        }

        private void NastaviNaslednjoPotezo(int zmagovalec)
        {
            // 1 = igralec, 2 = računalnik
            igra.IgralecNaVrsti = (zmagovalec == 1);
        }
    }
}
