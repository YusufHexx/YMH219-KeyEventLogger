namespace _2_KeyEventLogger
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            lblDurum = new Label();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            lstKayitlar = new ListBox();
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            pnlAlt = new Panel();
            lblEnSikTus = new Label();
            lblSayac = new Label();
            pnlUst.SuspendLayout();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(30, 41, 59);
            pnlUst.Controls.Add(lblDurum);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(684, 68);
            pnlUst.TabIndex = 0;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDurum.BackColor = Color.FromArgb(254, 226, 226);
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurum.ForeColor = Color.FromArgb(153, 27, 27);
            lblDurum.Location = new Point(484, 19);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(178, 30);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "Kayıt Durdu / Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 8.5F);
            lblAltBaslik.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltBaslik.Location = new Point(22, 39);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(341, 15);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Yalnızca uygulama penceresi aktifken klavye olaylarını kaydeder";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 12);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(161, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Key Event Logger";
            // 
            // lstKayitlar
            // 
            lstKayitlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKayitlar.BackColor = Color.FromArgb(15, 23, 42);
            lstKayitlar.BorderStyle = BorderStyle.FixedSingle;
            lstKayitlar.Font = new Font("Consolas", 10F);
            lstKayitlar.ForeColor = Color.FromArgb(56, 189, 248);
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.Location = new Point(22, 84);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(640, 242);
            lstKayitlar.TabIndex = 1;
            lstKayitlar.TabStop = false;
            // 
            // btnBaslat
            // 
            btnBaslat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBaslat.BackColor = Color.FromArgb(22, 163, 74);
            btnBaslat.Cursor = Cursors.Hand;
            btnBaslat.FlatAppearance.BorderSize = 0;
            btnBaslat.FlatStyle = FlatStyle.Flat;
            btnBaslat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBaslat.ForeColor = Color.White;
            btnBaslat.Location = new Point(22, 342);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(148, 38);
            btnBaslat.TabIndex = 2;
            btnBaslat.TabStop = false;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = false;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDurdur.BackColor = Color.FromArgb(220, 38, 38);
            btnDurdur.Cursor = Cursors.Hand;
            btnDurdur.FlatAppearance.BorderSize = 0;
            btnDurdur.FlatStyle = FlatStyle.Flat;
            btnDurdur.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDurdur.ForeColor = Color.White;
            btnDurdur.Location = new Point(182, 342);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(148, 38);
            btnDurdur.TabIndex = 3;
            btnDurdur.TabStop = false;
            btnDurdur.Text = " Durdur";
            btnDurdur.UseVisualStyleBackColor = false;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTemizle.BackColor = Color.FromArgb(100, 116, 139);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(342, 342);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(148, 38);
            btnTemizle.TabIndex = 4;
            btnTemizle.TabStop = false;
            btnTemizle.Text = " Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(502, 342);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(160, 38);
            btnKaydet.TabIndex = 5;
            btnKaydet.TabStop = false;
            btnKaydet.Text = " Dosyaya Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // pnlAlt
            // 
            pnlAlt.BackColor = Color.FromArgb(226, 232, 240);
            pnlAlt.Controls.Add(lblEnSikTus);
            pnlAlt.Controls.Add(lblSayac);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 396);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(684, 35);
            pnlAlt.TabIndex = 6;
            // 
            // lblEnSikTus
            // 
            lblEnSikTus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEnSikTus.AutoSize = true;
            lblEnSikTus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEnSikTus.ForeColor = Color.FromArgb(30, 41, 59);
            lblEnSikTus.Location = new Point(495, 9);
            lblEnSikTus.Name = "lblEnSikTus";
            lblEnSikTus.Size = new Size(69, 15);
            lblEnSikTus.TabIndex = 1;
            lblEnSikTus.Text = "En sık tuş: -";
            // 
            // lblSayac
            // 
            lblSayac.AutoSize = true;
            lblSayac.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSayac.ForeColor = Color.FromArgb(30, 41, 59);
            lblSayac.Location = new Point(22, 9);
            lblSayac.Name = "lblSayac";
            lblSayac.Size = new Size(90, 15);
            lblSayac.TabIndex = 0;
            lblSayac.Text = "Toplam kayıt: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(684, 431);
            Controls.Add(pnlAlt);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(lstKayitlar);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Key Event Logger";
            KeyDown += Form1_KeyDown;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblDurum;
        private ListBox lstKayitlar;
        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private Panel pnlAlt;
        private Label lblSayac;
        private Label lblEnSikTus;
    }
}