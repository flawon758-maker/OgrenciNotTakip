namespace OgrenciNotTakip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ders> dersler = new List<Ders>();

            while (true)
            {
                Console.WriteLine("\n--- Öğrenci Takip Sitemi ---");
                Console.WriteLine("1 - Ders Ekle");
                Console.WriteLine("2 - Dersleri Listele");
                Console.WriteLine("3 - Çıkış");
                Console.WriteLine("Seçiminiz : ");

                string secim = Console.ReadLine() ?? "";

                if (secim == "1")
                {
                    DersEkle(dersler);
                }
                else if (secim == "2")
                {
                    DersleriListele(dersler);
                }
                else if (secim == "3")
                {
                    Console.WriteLine("Çıkış Yapılıyor .....");
                    break;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim! Lütfen 1,2 veya 3 girin");
                }
            }
        }



        static void DersEkle(List<Ders> dersler)

        {
            Ders yeniDers = new Ders();

            Console.Write("Ders Adı : ");
            yeniDers.Ad = Console.ReadLine() ?? "";

            Console.Write("Kredi: ");
            yeniDers.Kredi = Convert.ToInt32(Console.ReadLine());

            Console.Write("Vize Notu: ");
            yeniDers.Vize = Convert.ToDouble(Console.ReadLine());

            Console.Write("Final Notu: ");
            yeniDers.Final = Convert.ToDouble(Console.ReadLine());

            dersler.Add(yeniDers);
            Console.WriteLine($"\n{yeniDers.Ad} dersi eklendi! Ortalama: {yeniDers.OrtalamaHesapla():F2}");
        }
        static void DersleriListele(List<Ders> dersler)
        {
            if (dersler.Count == 0)
            { Console.WriteLine("\nHenüz kayıtlı ders yok.");
                return;
            }
            Console.WriteLine("\n--- KAYITLI DERSLER ---");
            for (int i = 0; i < dersler.Count; i++)
            {
                Ders d = dersler[i];
                Console.WriteLine($"{i + 1}. {d.Ad} | Kredi: {d.Kredi} | Vize: {d.Vize} | Final: {d.Final} | Ort: {d.OrtalamaHesapla():F2");
            }
        }
    }
}

