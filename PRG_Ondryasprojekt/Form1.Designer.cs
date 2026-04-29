using System;
using System.Drawing;
using System.Windows.Forms;

namespace PRG_Ondryasprojekt
{
    partial class sibenice
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel_menu = new Panel();
            panel_levy = new Panel();
            panel_pravy = new Panel();
            panel_hlavicka = new Panel();
            panel_napoveda = new Panel();

            label_nazev = new Label();
            label_napoveda_menu = new Label();
            label_nebo = new Label();
            label_hadej = new Label();
            label_pocet_pokusu = new Label();
            label_pismena_nadpis = new Label();
            label_klavesnice_napoveda = new Label();
            label_pokusy_nadpis = new Label();
            label_slovo = new Label();
            label_pismena_pouzita = new Label();
            label_napoveda_nadpis = new Label();
            label_napoveda_text = new Label();

            btn_nahodne = new Button();
            btn_vlastni = new Button();
            btn_konec = new Button();
            btn_zpet = new Button();
            btn_napoveda = new Button();
            btn_napoveda_zpet = new Button();

            textbox_vlastni = new TextBox();
            picturebox_hra = new PictureBox();
            picturebox_pokusy = new PictureBox();

            // FORMULAR
            this.Text = "Sibenice";
            this.Width = 1004;
            this.Height = 660;
            this.BackColor = Color.FromArgb(42, 28, 12);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += new EventHandler(sibenice_Load);
            this.KeyPress += new KeyPressEventHandler(Stisknuta_Klavesa);

            // HLAVICKA
            panel_hlavicka.BackColor = Color.FromArgb(28, 16, 6);
            panel_hlavicka.Location = new Point(0, 0);
            panel_hlavicka.Size = new Size(1004, 72);

            label_nazev.Text = "SIBENICE";
            label_nazev.Font = new Font("Arial", 26, FontStyle.Bold);
            label_nazev.ForeColor = Color.FromArgb(245, 220, 180);
            label_nazev.Location = new Point(24, 15);
            label_nazev.Size = new Size(280, 45);

            panel_hlavicka.Controls.Add(label_nazev);

            // MENU
            panel_menu.BackColor = Color.FromArgb(42, 28, 12);
            panel_menu.Location = new Point(0, 72);
            panel_menu.Size = new Size(1004, 548);
            panel_menu.Visible = true;

            label_napoveda_menu.Text = "VYBERTE ZPUSOB HRY";
            label_napoveda_menu.Font = new Font("Arial", 9, FontStyle.Bold);
            label_napoveda_menu.ForeColor = Color.FromArgb(200, 150, 80);
            label_napoveda_menu.Location = new Point(322, 150);
            label_napoveda_menu.Size = new Size(360, 22);
            label_napoveda_menu.TextAlign = ContentAlignment.MiddleCenter;

            btn_nahodne.Text = "Hadat nahodne slovo";
            btn_nahodne.Font = new Font("Arial", 13, FontStyle.Bold);
            btn_nahodne.Location = new Point(322, 186);
            btn_nahodne.Size = new Size(360, 56);
            btn_nahodne.BackColor = Color.FromArgb(28, 16, 6);
            btn_nahodne.ForeColor = Color.FromArgb(245, 220, 180);
            btn_nahodne.FlatStyle = FlatStyle.Flat;
            btn_nahodne.FlatAppearance.BorderColor = Color.FromArgb(160, 110, 50);
            btn_nahodne.FlatAppearance.BorderSize = 2;
            btn_nahodne.Cursor = Cursors.Hand;
            btn_nahodne.Click += new EventHandler(btn_nahodne_Click);

            label_nebo.Text = "-- nebo --";
            label_nebo.Font = new Font("Arial", 9, FontStyle.Bold);
            label_nebo.ForeColor = Color.FromArgb(130, 100, 60);
            label_nebo.Location = new Point(322, 256);
            label_nebo.Size = new Size(360, 30);
            label_nebo.TextAlign = ContentAlignment.MiddleCenter;

            textbox_vlastni.Font = new Font("Arial", 12);
            textbox_vlastni.Location = new Point(322, 300);
            textbox_vlastni.Size = new Size(248, 30);
            textbox_vlastni.MaxLength = 24;
            textbox_vlastni.BackColor = Color.FromArgb(60, 40, 18);
            textbox_vlastni.ForeColor = Color.FromArgb(245, 220, 180);
            textbox_vlastni.BorderStyle = BorderStyle.FixedSingle;

            btn_vlastni.Text = "Vlastni";
            btn_vlastni.Font = new Font("Arial", 10, FontStyle.Bold);
            btn_vlastni.Location = new Point(574, 296);
            btn_vlastni.Size = new Size(108, 38);
            btn_vlastni.BackColor = Color.FromArgb(139, 94, 42);
            btn_vlastni.ForeColor = Color.FromArgb(245, 220, 180);
            btn_vlastni.FlatStyle = FlatStyle.Flat;
            btn_vlastni.FlatAppearance.BorderSize = 0;
            btn_vlastni.Cursor = Cursors.Hand;
            btn_vlastni.Click += new EventHandler(btn_vlastni_Click);

            btn_napoveda.Text = "Napoveda";
            btn_napoveda.Font = new Font("Arial", 9, FontStyle.Bold);
            btn_napoveda.Location = new Point(432, 360);
            btn_napoveda.Size = new Size(140, 36);
            btn_napoveda.BackColor = Color.FromArgb(42, 28, 12);
            btn_napoveda.ForeColor = Color.FromArgb(245, 220, 180);
            btn_napoveda.FlatStyle = FlatStyle.Flat;
            btn_napoveda.FlatAppearance.BorderColor = Color.FromArgb(160, 110, 50);
            btn_napoveda.Cursor = Cursors.Hand;
            btn_napoveda.Click += new EventHandler(btn_napoveda_Click);

            btn_konec.Text = "Konec";
            btn_konec.Font = new Font("Arial", 9, FontStyle.Bold);
            btn_konec.Location = new Point(432, 414);
            btn_konec.Size = new Size(140, 36);
            btn_konec.BackColor = Color.FromArgb(42, 28, 12);
            btn_konec.ForeColor = Color.FromArgb(180, 60, 60);
            btn_konec.FlatStyle = FlatStyle.Flat;
            btn_konec.FlatAppearance.BorderColor = Color.FromArgb(180, 60, 60);
            btn_konec.Cursor = Cursors.Hand;
            btn_konec.Click += new EventHandler(btn_konec_Click);

            panel_menu.Controls.Add(label_napoveda_menu);
            panel_menu.Controls.Add(btn_nahodne);
            panel_menu.Controls.Add(label_nebo);
            panel_menu.Controls.Add(textbox_vlastni);
            panel_menu.Controls.Add(btn_vlastni);
            panel_menu.Controls.Add(btn_napoveda);
            panel_menu.Controls.Add(btn_konec);

            // PANEL NAPOVEDY
            panel_napoveda.BackColor = Color.FromArgb(42, 28, 12);
            panel_napoveda.Location = new Point(0, 72);
            panel_napoveda.Size = new Size(1004, 548);
            panel_napoveda.Visible = false;

            label_napoveda_nadpis.Text = "NAPOVEDA";
            label_napoveda_nadpis.Font = new Font("Arial", 20, FontStyle.Bold);
            label_napoveda_nadpis.ForeColor = Color.FromArgb(245, 220, 180);
            label_napoveda_nadpis.Location = new Point(30, 20);
            label_napoveda_nadpis.Size = new Size(300, 40);

            label_napoveda_text.Font = new Font("Arial", 11);
            label_napoveda_text.ForeColor = Color.FromArgb(245, 220, 180);
            label_napoveda_text.Location = new Point(30, 80);
            label_napoveda_text.Size = new Size(600, 380);
            label_napoveda_text.Text =
                "PRAVIDLA HRY:" +
                "\r\n\r\n" +
                "1. Vyber jestli chces hadat nahodne slovo" +
                "\r\n" +
                "   nebo zadej vlastni slovo." +
                "\r\n\r\n" +
                "2. Hadej pismena stisknutim klavesy." +
                "\r\n\r\n" +
                "3. Kdyz hadnes spravne pismeno, objevi se" +
                "\r\n" +
                "   na spravnem miste ve slove." +
                "\r\n\r\n" +
                "4. Kdyz hadnes spatne, pribude cast" +
                "\r\n" +
                "   sibenice a panacka." +
                "\r\n\r\n" +
                "5. Mas celkem 14 pokusu." +
                "\r\n\r\n" +
                "6. Pokud uhadnes cele slovo drive nez" +
                "\r\n" +
                "   se dokreslí panacek, vyhravas!" +
                "\r\n\r\n" +
                "7. Pouzita pismena se zobrazuji vpravo.";

            btn_napoveda_zpet.Text = "Zpet do menu";
            btn_napoveda_zpet.Font = new Font("Arial", 10, FontStyle.Bold);
            btn_napoveda_zpet.Location = new Point(432, 470);
            btn_napoveda_zpet.Size = new Size(140, 36);
            btn_napoveda_zpet.BackColor = Color.FromArgb(139, 94, 42);
            btn_napoveda_zpet.ForeColor = Color.FromArgb(245, 220, 180);
            btn_napoveda_zpet.FlatStyle = FlatStyle.Flat;
            btn_napoveda_zpet.FlatAppearance.BorderSize = 0;
            btn_napoveda_zpet.Cursor = Cursors.Hand;
            btn_napoveda_zpet.Click += new EventHandler(btn_napoveda_zpet_Click);

            panel_napoveda.Controls.Add(label_napoveda_nadpis);
            panel_napoveda.Controls.Add(label_napoveda_text);
            panel_napoveda.Controls.Add(btn_napoveda_zpet);

            
            // HRA - LEVY PANEL
            panel_levy.BackColor = Color.FromArgb(28, 16, 6);
            panel_levy.Location = new Point(0, 72);
            panel_levy.Size = new Size(340, 548);
            panel_levy.Visible = false;

            picturebox_hra.BackColor = Color.FromArgb(28, 16, 6);
            picturebox_hra.Location = new Point(20, 20);
            picturebox_hra.Size = new Size(300, 400);
            picturebox_hra.Paint += new System.Windows.Forms.PaintEventHandler(PictureBox_Kresleni);

            label_pokusy_nadpis.Text = "POKUSY:";
            label_pokusy_nadpis.Font = new Font("Arial", 8, FontStyle.Bold);
            label_pokusy_nadpis.ForeColor = Color.FromArgb(200, 150, 80);
            label_pokusy_nadpis.Location = new Point(20, 428);
            label_pokusy_nadpis.Size = new Size(300, 18);

            picturebox_pokusy.BackColor = Color.FromArgb(28, 16, 6);
            picturebox_pokusy.Location = new Point(20, 448);
            picturebox_pokusy.Size = new Size(300, 22);
            picturebox_pokusy.Paint += new System.Windows.Forms.PaintEventHandler(PictureBox_Pokusy);

            label_pocet_pokusu.Font = new Font("Arial", 8);
            label_pocet_pokusu.ForeColor = Color.FromArgb(200, 150, 80);
            label_pocet_pokusu.Location = new Point(20, 472);
            label_pocet_pokusu.Size = new Size(300, 18);

            panel_levy.Controls.Add(picturebox_hra);
            panel_levy.Controls.Add(label_pokusy_nadpis);
            panel_levy.Controls.Add(picturebox_pokusy);
            panel_levy.Controls.Add(label_pocet_pokusu);

            // HRA - PRAVY PANEL
            panel_pravy.BackColor = Color.FromArgb(42, 28, 12);
            panel_pravy.Location = new Point(340, 72);
            panel_pravy.Size = new Size(664, 548);
            panel_pravy.Visible = false;

            btn_zpet.Text = "<- Menu";
            btn_zpet.Font = new Font("Arial", 9, FontStyle.Bold);
            btn_zpet.Location = new Point(520, 16);
            btn_zpet.Size = new Size(110, 34);
            btn_zpet.BackColor = Color.FromArgb(42, 28, 12);
            btn_zpet.ForeColor = Color.FromArgb(245, 220, 180);
            btn_zpet.FlatStyle = FlatStyle.Flat;
            btn_zpet.FlatAppearance.BorderColor = Color.FromArgb(130, 100, 60);
            btn_zpet.Cursor = Cursors.Hand;
            btn_zpet.Click += new EventHandler(btn_zpet_Click);

            label_hadej.Text = "HADEJ PISMENA";
            label_hadej.Font = new Font("Arial", 16, FontStyle.Bold);
            label_hadej.ForeColor = Color.FromArgb(245, 220, 180);
            label_hadej.Location = new Point(28, 14);
            label_hadej.Size = new Size(420, 36);

            label_slovo.Font = new Font("Courier New", 28, FontStyle.Bold);
            label_slovo.ForeColor = Color.FromArgb(245, 220, 180);
            label_slovo.BackColor = Color.FromArgb(42, 28, 12);
            label_slovo.Location = new Point(10, 60);
            label_slovo.Size = new Size(640, 74);

            label_pismena_nadpis.Text = "POUZITA PISMENA:";
            label_pismena_nadpis.Font = new Font("Arial", 8, FontStyle.Bold);
            label_pismena_nadpis.ForeColor = Color.FromArgb(200, 150, 80);
            label_pismena_nadpis.Location = new Point(28, 150);
            label_pismena_nadpis.Size = new Size(200, 20);

            label_pismena_pouzita.Font = new Font("Courier New", 14, FontStyle.Bold);
            label_pismena_pouzita.ForeColor = Color.FromArgb(245, 220, 180);
            label_pismena_pouzita.BackColor = Color.FromArgb(42, 28, 12);
            label_pismena_pouzita.Location = new Point(28, 175);
            label_pismena_pouzita.Size = new Size(600, 200);

            label_klavesnice_napoveda.Text = "Stiskni klavesu pro hadani";
            label_klavesnice_napoveda.Font = new Font("Arial", 8);
            label_klavesnice_napoveda.ForeColor = Color.FromArgb(130, 100, 60);
            label_klavesnice_napoveda.Location = new Point(220, 450);
            label_klavesnice_napoveda.Size = new Size(220, 20);

            panel_pravy.Controls.Add(btn_zpet);
            panel_pravy.Controls.Add(label_hadej);
            panel_pravy.Controls.Add(label_slovo);
            panel_pravy.Controls.Add(label_pismena_nadpis);
            panel_pravy.Controls.Add(label_pismena_pouzita);
            panel_pravy.Controls.Add(label_klavesnice_napoveda);

            this.Controls.Add(panel_pravy);
            this.Controls.Add(panel_levy);
            this.Controls.Add(panel_napoveda);
            this.Controls.Add(panel_menu);
            this.Controls.Add(panel_hlavicka);
        }

        #endregion

        private Panel panel_menu;
        private Panel panel_levy;
        private Panel panel_pravy;
        private Panel panel_hlavicka;
        private Panel panel_napoveda;

        private Label label_nazev;
        private Label label_napoveda_menu;
        private Label label_nebo;
        private Label label_hadej;
        private Label label_pocet_pokusu;
        private Label label_pismena_nadpis;
        private Label label_pismena_pouzita;
        private Label label_klavesnice_napoveda;
        private Label label_pokusy_nadpis;
        private Label label_slovo;
        private Label label_napoveda_nadpis;
        private Label label_napoveda_text;

        private Button btn_nahodne;
        private Button btn_vlastni;
        private Button btn_konec;
        private Button btn_zpet;
        private Button btn_napoveda;
        private Button btn_napoveda_zpet;

        private TextBox textbox_vlastni;
        private PictureBox picturebox_hra;
        private PictureBox picturebox_pokusy;
    }
}