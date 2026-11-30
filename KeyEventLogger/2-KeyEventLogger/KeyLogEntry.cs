using System;

namespace _2_KeyEventLogger
{
    public class KeyLogEntry
    {
        public DateTime Zaman { get; set; }
        public string TusAdi { get; set; }
        public int TusKodu { get; set; }
        public bool ShiftBasili { get; set; }
        public bool CtrlBasili { get; set; }
        public bool AltBasili { get; set; }

        //Herhangi bir tuşa basıldığında tuşa ait bilgileri değişkenlere atadığımız metod
        public KeyLogEntry(Keys keyData, Keys keyCode)
        {
            Zaman = DateTime.Now;
            TusAdi = keyCode.ToString();
            TusKodu = (int)keyCode;
            ShiftBasili = (keyData & Keys.Shift) == Keys.Shift;
            CtrlBasili = (keyData & Keys.Control) == Keys.Control;
            AltBasili = (keyData & Keys.Alt) == Keys.Alt;
        }

        //Eğer tuşa basarken aynı anda ctrl, alt veya shift tuslarına basmıssak onu okunabilir mente dönderen metodumuz
        public string ModifikatorMetni()
        {
            List<string> modlar = new List<string>();
            if (CtrlBasili) modlar.Add("Ctrl");
            if (AltBasili) modlar.Add("Alt");
            if (ShiftBasili) modlar.Add("Shift");

            return modlar.Count > 0 ? $" [{string.Join("+", modlar)}]" : "";
        }

        // string sınıfındaki ToString metodunu override ettik. Tuş basılmalarını istediğimiz formatta yazacak
        public override string ToString()
        {
            return $"[{Zaman:dd.MM.yyyy HH:mm:ss.fff}]  Tuş: {TusAdi,-15} (Kod: {TusKodu}){ModifikatorMetni()}";
        }
    }
}