using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace _2_KeyEventLogger
{
    public class KeyLoggerManager
    {
        private readonly List<KeyLogEntry> _kayitlar = new List<KeyLogEntry>();

        public bool KayitAktif { get; private set; } = false;
        public int ToplamKayitSayisi => _kayitlar.Count;
        public IReadOnlyList<KeyLogEntry> Kayitlar => _kayitlar.AsReadOnly();

        public void Baslat()
        {
            KayitAktif = true;
        }

        public void Durdur()
        {
            KayitAktif = false;
        }
        //Tuşa basıldığında listeye ekleme metodu
        public KeyLogEntry? TusEkle(Keys keyData, Keys keyCode)
        {
            if (!KayitAktif) return null;

            var yeniKayit = new KeyLogEntry(keyData, keyCode);
            _kayitlar.Add(yeniKayit);
            return yeniKayit;
        }

        public void Temizle()
        {
            _kayitlar.Clear();
        }

        //Klavyede en sık bastığımız tuş
        public string EnSikKullanilanTusBilgisi()
        {
            if (_kayitlar.Count == 0)
                return "En sık tuş: -";

            var enSik = _kayitlar.GroupBy(k => k.TusAdi).OrderByDescending(g => g.Count()).First();

            return $"En sık tuş: {enSik.Key} ({enSik.Count()} kez)";
        }

        //Dosyaya kaydettiğimiz metod. Foreach ile kayit listesini dönüyoruz
        public void DosyayaKaydet(string dosyaYolu)
        {
            if (_kayitlar.Count == 0)
                throw new InvalidOperationException("Kaydedilecek herhangi bir tuş kaydı bulunmuyor.");

            using (StreamWriter writer = new StreamWriter(dosyaYolu, false, Encoding.UTF8))
            {
                writer.WriteLine("==========================================================");
                writer.WriteLine("       Key Event Logger KAYIT RAPORU     ");
                writer.WriteLine($"       Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                writer.WriteLine($"       Toplam Kayıt Sayısı: {_kayitlar.Count}");
                writer.WriteLine("==========================================================");
                writer.WriteLine();

                foreach (var kayit in _kayitlar)
                {
                    writer.WriteLine(kayit.ToString());
                }
            }
        }
    }
}