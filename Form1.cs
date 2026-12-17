using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ShutdownTimerByBow
{
    public partial class Form1 : Form
    {
        int sisa = 0;
        System.Windows.Forms.Timer t = new System.Windows.Forms.Timer(); TextBox txt;
        NotifyIcon tray = new NotifyIcon();
        public Form1()
        {
            InitializeComponent();
            this.Text = "Shutdown Timer - by bow";
            this.Size = new Size(420, 320);
            this.BackColor = Color.FromArgb(30, 30, 30);

            Label l1 = new Label();
            l1.Text = "Isi menit saja (30 = 30 menit)";
            l1.ForeColor = Color.White;
            l1.Font = new Font("Arial", 12, FontStyle.Bold);
            l1.Location = new Point(30, 20);
            l1.Size = new Size(360, 30);
            this.Controls.Add(l1);

            txt = new TextBox();
            txt.Text = "30";
            txt.Font = new Font("Arial", 16, FontStyle.Bold);
            txt.Location = new Point(30, 60);
            txt.Size = new Size(200, 40);
            txt.TextAlign = HorizontalAlignment.Center;
            this.Controls.Add(txt);
            Label lblHitung = new Label();
            lblHitung.Name = "lblHitung";
            lblHitung.Text = "Sisa waktu: -";
            lblHitung.ForeColor = Color.Yellow;
            lblHitung.Font = new Font("Arial", 12, FontStyle.Bold);
            lblHitung.Location = new Point(30, 90);
            lblHitung.Size = new Size(340, 30);
            this.Controls.Add(lblHitung);
            Button b1 = new Button();
            b1.Text = "SHUTDOWN";
            b1.Font = new Font("Arial", 14, FontStyle.Bold);
            b1.BackColor = Color.Red;
            b1.ForeColor = Color.White;
            b1.Location = new Point(30, 140);
            b1.Size = new Size(340, 60);
            b1.Click += (s, e) =>
            {
                int m = 30; int.TryParse(txt.Text, out m);
                sisa = m * 60; t.Interval = 1000; t.Tick += Tick; t.Start();
                MessageBox.Show("Akan shutdown dalam " + m + " menit!");
            };
            this.Controls.Add(b1);

            Button b2 = new Button();
            b2.Text = "BATAL";
            b2.Font = new Font("Arial", 12, FontStyle.Bold);
            b2.BackColor = Color.Gray;
            b2.ForeColor = Color.White;
            b2.Location = new Point(30, 145);
            b2.Size = new Size(340, 45);
            b2.Click += (s, e) => { t.Stop(); try { Process.Start("shutdown", "/a"); } catch { } MessageBox.Show("Dibatalkan!"); };
            this.Controls.Add(b2);
            lblHitung.BringToFront();
            tray.Icon = this.Icon;
            tray.Text = "Shutdown Timer - by bow";
            tray.Visible = false;
            tray.DoubleClick += (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; tray.Visible = false; };
            this.Resize += (s, e) => { if (this.WindowState == FormWindowState.Minimized) { tray.Visible = true; this.Hide(); } };
        }
        void Tick(object s, EventArgs e)
        {
            sisa--;
            int m = sisa / 60;
            int d = sisa % 60;
            var lbl = this.Controls["lblHitung"] as Label;
            if (lbl != null) lbl.Text = "Sisa waktu: " + m + ":" + d.ToString("00");
            if (sisa <= 0) { t.Stop(); Process.Start("shutdown", "/s /t 0"); }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}