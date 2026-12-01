namespace OgrenciNotTakip
{
    internal class Ders
    {
        public string Ad { get; set; } = string.Empty;
        public int Kredi { get; set; }
        public double Vize { get; set; }
        public double Final { get; set; }

        public double OrtalamaHesapla()
        {
            return (Vize * 0.4) + (Final * 0.6);
        }
    }
}   