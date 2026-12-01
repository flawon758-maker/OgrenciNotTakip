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
        public string HarfNotuHesapla()
        {
            double ort = OrtalamaHesapla();

            if (ort >= 90)
                return "AA";
            else if (ort >= 85)
                return "BA";
            else if (ort >= 80)
                return "BB";
            else if (ort >= 75)
                return "CB";
            else if (ort >= 70)
                return "CC";
            else if (ort >= 65)
                return "DC";
            else if (ort >= 60)
                return "DD";
            else
                return "FF";
        }
        public double HarfNotuKatsayisi()
        {
            string harfNotu = HarfNotuHesapla();
            switch (harfNotu)
            {
                case "AA":
                    return 4.0;
                case "BA":
                    return 3.5;
                case "BB":
                    return 3.0;
                case "CB":
                    return 2.5;
                case "CC":
                    return 2.0;
                case "DC":
                    return 1.5;
                case "DD":
                    return 1.0;
                default:
                    return 0.0; // FF
            }
        }
    }
}   