using System;
using System.Drawing;
using System.Windows.Forms;

namespace _2_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly KeyLoggerManager _loggerManager = new KeyLoggerManager();

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            ArayuzDurumunuGuncelle();
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            _loggerManager.Baslat();
            ArayuzDurumunuGuncelle();
            lstKayitlar.Focus();
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            _loggerManager.Durdur();
            ArayuzDurumunuGuncelle();
            lstKayitlar.Focus();
        }

        //Önceki kaydı temizlemek için
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            if (_loggerManager.ToplamKayitSayisi == 0)
            {
                MessageBox.Show("Temizlenecek kayıt bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = MessageBox.Show("Listedeki tüm tuş kayıtları silinecek. Emin misiniz?", "Kayıtları Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                _loggerManager.Temizle();
                lstKayitlar.Items.Clear();
                IstatistikleriGuncelle();
            }
            lstKayitlar.Focus();
        }

        //KeyLog_ ile başlayan txt dosyasına kaydettiğimiz bölüm
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (_loggerManager.ToplamKayitSayisi == 0)
                {
                    MessageBox.Show("Dosyaya kaydedilecek kayıt bulunamadı. Önce kayıt başlatıp tuşlara basın.",
                                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kayıt aktifse diyalog açılırken geçici olarak durdurup kullanıcıya soruyoruz
                bool oncedenAktifti = _loggerManager.KayitAktif;
                if (oncedenAktifti)
                {
                    _loggerManager.Durdur();
                    ArayuzDurumunuGuncelle();
                }
                //Log oluşturduğumuz bölüm
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Tuş Kayıtlarını Kaydet";
                    sfd.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
                    sfd.FileName = $"KeyLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        _loggerManager.DosyayaKaydet(sfd.FileName);
                        MessageBox.Show("Kayıtlar başarıyla dosyaya aktarıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken bir hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lstKayitlar.Focus();
            }
        }

        //Her tuşa basıldığında form listeye ekleyecek
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_loggerManager.KayitAktif) return;

            var eklenenKayit = _loggerManager.TusEkle(e.KeyData, e.KeyCode);
            if (eklenenKayit != null)
            {
                lstKayitlar.Items.Add(eklenenKayit.ToString());
                // Otomatik en alta kaydırıyoruz
                lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
                IstatistikleriGuncelle();
            }

            // Space veya enter gibi tuşlar form üzerindeki butonları tetiklemesin diye yazdık
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        //Arayüzdeki labelleri ve butonların basılmasını ayarlıyoruz
        private void ArayuzDurumunuGuncelle()
        {
            if (_loggerManager.KayitAktif)
            {
                lblDurum.Text = "Kayıt Aktif";
                lblDurum.BackColor = Color.FromArgb(220, 252, 231);
                lblDurum.ForeColor = Color.FromArgb(22, 101, 52);

                btnBaslat.Enabled = false;
                btnDurdur.Enabled = true;
            }
            else
            {
                lblDurum.Text = "Kayıt Durdu / Hazır";
                lblDurum.BackColor = Color.FromArgb(254, 226, 226);
                lblDurum.ForeColor = Color.FromArgb(153, 27, 27);

                btnBaslat.Enabled = true;
                btnDurdur.Enabled = false;
            }
        }

        private void IstatistikleriGuncelle()
        {
            lblSayac.Text = $"Toplam kayıt: {_loggerManager.ToplamKayitSayisi}";
            lblEnSikTus.Text = _loggerManager.EnSikKullanilanTusBilgisi();
        }
    }
}