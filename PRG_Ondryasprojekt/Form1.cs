using System;
using System.Drawing;
using System.Windows.Forms;

namespace PRG_Ondryasprojekt
{
    public partial class sibenice : Form
    {
        string[] seznam_slov = {
            "auto", "strom", "dum", "pocitac", "ucitel", "skola",
            "jazyk", "telefon", "kniha", "zahrada", "mesto", "pes", "kocka",
            "hrnek", "letadlo", "vlak", "internet", "sesit",
            "stul", "zidle", "okno", "hory", "reka", "klic", "slunce",
            "budik", "knihovna", "robot", "mapa", "lampa", "lednice",
            "televize", "radio", "kytara", "piano", "cokolada",
            "zmrzlina", "hriste", "kolo", "batoh", "posta"
        };

        string hadane_slovo = "";

        char[] stav_slova = new char[50];
        int delka_slova = 0;

        char[] pouzita_pismena = new char[30];
        int pocet_pouzitych = 0;

        int spatne_pokusy = 0;
        int max_pokusy = 14;
        bool konec_hry = false;

        Random nahoda = new Random();

        public sibenice()
        {
            InitializeComponent();
        }

        private void sibenice_Load(object sender, EventArgs e)
        {
            
        }

        // otevre panel napovedy
        private void btn_napoveda_Click(object sender, EventArgs e)
        {
            panel_menu.Visible = false;
            panel_napoveda.Visible = true;
        }

        // zavre panel napovedy a vrati do menu
        private void btn_napoveda_zpet_Click(object sender, EventArgs e)
        {
            panel_napoveda.Visible = false;
            panel_menu.Visible = true;
        }

        private void btn_nahodne_Click(object sender, EventArgs e)
        {
            int index = nahoda.Next(0, seznam_slov.Length);
            hadane_slovo = seznam_slov[index];
            SpustitHru();
        }

        private void btn_vlastni_Click(object sender, EventArgs e)
        {
            if (textbox_vlastni.Text == "")
            {
                MessageBox.Show("Zadne slovo jsi nezadal!");
                return;
            }

            hadane_slovo = textbox_vlastni.Text.ToLower();
            SpustitHru();
        }

        private void SpustitHru()
        {
            delka_slova = hadane_slovo.Length;

            for (int i = 0; i < delka_slova; i++)
            {
                stav_slova[i] = '_';
            }

            spatne_pokusy = 0;
            konec_hry = false;
            pocet_pouzitych = 0;

            ObnovitSlovo();

            panel_menu.Visible = false;
            panel_levy.Visible = true;
            panel_pravy.Visible = true;

            picturebox_hra.Refresh();
            picturebox_pokusy.Refresh();

            this.KeyPreview = true;
        }

        private void Stisknuta_Klavesa(object sender, KeyPressEventArgs e)
        {
            if (konec_hry == true)
            {
                return;
            }

            if (panel_levy.Visible == false)
            {
                return;
            }

            char pismeno = e.KeyChar;

            bool uz_pouzite = false;
            for (int i = 0; i < pocet_pouzitych; i++)
            {
                if (pouzita_pismena[i] == pismeno)
                {
                    uz_pouzite = true;
                    break;
                }
            }

            if (uz_pouzite == true)
            {
                return;
            }

            pouzita_pismena[pocet_pouzitych] = pismeno;
            pocet_pouzitych++;

            bool bylo_spravne = false;
            for (int i = 0; i < delka_slova; i++)
            {
                if (hadane_slovo[i] == pismeno)
                {
                    stav_slova[i] = pismeno;
                    bylo_spravne = true;
                }
            }

            if (bylo_spravne == false)
            {
                spatne_pokusy++;
            }

            ObnovitSlovo();
            picturebox_hra.Refresh();
            picturebox_pokusy.Refresh();

            // kontrola vyhry
            bool vyhral = true;
            for (int i = 0; i < delka_slova; i++)
            {
                if (stav_slova[i] == '_')
                {
                    vyhral = false;
                    break;
                }
            }

            if (vyhral == true)
            {
                konec_hry = true;
                MessageBox.Show("Vyhral jsi! Slovo bylo: " + hadane_slovo);
                JitDoMenu();
                return;
            }

            if (spatne_pokusy >= max_pokusy)
            {
                konec_hry = true;
                MessageBox.Show("Prohral jsi! Slovo bylo: " + hadane_slovo);
                JitDoMenu();
            }
        }

        private void ObnovitSlovo()
        {
            string zobrazeni = "";
            for (int i = 0; i < delka_slova; i++)
            {
                zobrazeni = zobrazeni + stav_slova[i] + " ";
            }
            label_slovo.Text = zobrazeni;

            int zbyva = max_pokusy - spatne_pokusy;
            label_pocet_pokusu.Text = "Zbyvá: " + zbyva + " z " + max_pokusy;

            if (zbyva <= 3)
            {
                label_pocet_pokusu.ForeColor = Color.FromArgb(180, 60, 60);
            }
            else
            {
                label_pocet_pokusu.ForeColor = Color.FromArgb(200, 150, 80);
            }

            string pismena_text = "";
            for (int i = 0; i < pocet_pouzitych; i++)
            {
                pismena_text = pismena_text + pouzita_pismena[i] + " ";
            }
            label_pismena_pouzita.Text = pismena_text;
        }

        // kresleni kolecek pokusu
        private void PictureBox_Pokusy(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Pen pero_obrys = new Pen(Color.FromArgb(160, 110, 50), 1);
            SolidBrush brush_spatny = new SolidBrush(Color.FromArgb(180, 60, 60));
            SolidBrush brush_zbyvajici = new SolidBrush(Color.FromArgb(60, 40, 18));

            int velikost = 16;
            int mezera = 4;

            for (int i = 0; i < max_pokusy; i++)
            {
                int x = i * (velikost + mezera);
                int y = 0;

                if (i < spatne_pokusy)
                {
                    g.FillEllipse(brush_spatny, x, y, velikost, velikost);
                }
                else
                {
                    g.FillEllipse(brush_zbyvajici, x, y, velikost, velikost);
                }

                g.DrawEllipse(pero_obrys, x, y, velikost, velikost);
            }

            pero_obrys.Dispose();
            brush_spatny.Dispose();
            brush_zbyvajici.Dispose();
        }

        // kresleni sibenice
        private void PictureBox_Kresleni(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int n = spatne_pokusy;

            Pen pero = new Pen(Color.FromArgb(245, 220, 180), 3);
            Pen pero_hnede = new Pen(Color.FromArgb(160, 110, 50), 3);
            Pen pero_cervena = new Pen(Color.FromArgb(180, 60, 60), 3);

            if (n >= 1) { g.DrawLine(pero, 20, 380, 160, 380); }
            if (n >= 2) { g.DrawLine(pero, 90, 380, 90, 40); }
            if (n >= 3) { g.DrawLine(pero, 90, 40, 210, 40); }
            if (n >= 4) { g.DrawLine(pero_hnede, 210, 40, 210, 82); }
            if (n >= 5) { g.DrawEllipse(pero, 192, 82, 36, 36); }
            if (n >= 6) { g.DrawLine(pero, 210, 118, 210, 210); }
            if (n >= 7) { g.DrawLine(pero, 210, 148, 175, 188); }
            if (n >= 8) { g.DrawLine(pero, 210, 148, 245, 188); }
            if (n >= 9) { g.DrawLine(pero, 210, 210, 175, 268); }
            if (n >= 10) { g.DrawLine(pero, 210, 210, 245, 268); }
            if (n >= 11)
            {
                g.DrawLine(pero_cervena, 200, 92, 206, 98);
                g.DrawLine(pero_cervena, 206, 92, 200, 98);
            }
            if (n >= 12)
            {
                g.DrawLine(pero_cervena, 214, 92, 220, 98);
                g.DrawLine(pero_cervena, 220, 92, 214, 98);
            }
            if (n >= 13)
            {
                g.DrawArc(pero_cervena, 200, 108, 20, 10, 0, 180);
            }

            pero.Dispose();
            pero_hnede.Dispose();
            pero_cervena.Dispose();
        }

        private void btn_zpet_Click(object sender, EventArgs e)
        {
            JitDoMenu();
        }

        private void JitDoMenu()
        {
            konec_hry = false;
            textbox_vlastni.Text = "";
            label_slovo.Text = "";
            label_pocet_pokusu.Text = "";
            label_pismena_pouzita.Text = "";

            panel_levy.Visible = false;
            panel_pravy.Visible = false;
            panel_menu.Visible = true;
        }

        private void btn_konec_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}