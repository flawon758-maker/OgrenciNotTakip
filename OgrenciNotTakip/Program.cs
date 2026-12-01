using System.Text.Json;

namespace OgrenciNotTakip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ders> dersler = VerileriYukle();

            while (true)
            {
                Console.WriteLine("\n--- Öğrenci Takip Sistemi ---");
                Console.WriteLine("1 - Ders Ekle");
                Console.WriteLine("2 - Dersleri Listele");
                Console.WriteLine("3 - GNO Hesapla");
                Console.WriteLine("4 - Ders Sil");
                Console.WriteLine("5 - Çıkış");
                Console.Write("Seçiminiz : ");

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
                    GnoHesapla(dersler);
                }
                else if (secim == "4")
                {
                    DersSil(dersler);
                }
                else if (secim == "5")
                {
                    Console.WriteLine("Çıkış Yapılıyor .....");
                    break;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim! Lütfen 1 ila 5 arasında bir seçim yapın.");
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
            VerileriKaydet(dersler);
            Console.WriteLine($"\n{yeniDers.Ad} dersi eklendi! Ortalama: {yeniDers.OrtalamaHesapla():F2} ({yeniDers.HarfNotuKatsayisi()})");
        }

        static void DersleriListele(List<Ders> dersler)
        {
            if (dersler.Count == 0)
            {
                Console.WriteLine("\nHenüz kayıtlı ders yok.");
                return;
            }

            Console.WriteLine("\n--- KAYITLI DERSLER ---");
            for (int i = 0; i < dersler.Count; i++)
            {
                Ders d = dersler[i];
                Console.WriteLine($"{i + 1}. {d.Ad} | Kredi: {d.Kredi} | Vize: {d.Vize} | Final: {d.Final} | Ort: {d.OrtalamaHesapla():F2} | Harf Notu: {d.HarfNotuKatsayisi()}");
            }
        }

        static void GnoHesapla(List<Ders> dersler)
        {
            if (dersler.Count == 0)
            {
                Console.WriteLine("\nGNO Hesaplanamaz. Henüz kayıtlı ders yok.");
                return;
            }

            double toplamKredi = 0;
            double toplamPuan = 0;
            for (int i = 0; i < dersler.Count; i++)
            {
                toplamPuan += dersler[i].HarfNotuKatsayisi() * dersler[i].Kredi;
                toplamKredi += dersler[i].Kredi;
            }

            double gno = toplamPuan / toplamKredi;
            Console.WriteLine($"Toplam Kredi: {toplamKredi}");
            Console.WriteLine($"Genel Not Ortalamanız (GNO): {gno:F2} / 4.00");
        }

        static void DersSil(List<Ders> dersler)
        {
            if (dersler.Count == 0)
            {
                Console.WriteLine("\nSilinecek kayıtlı ders yok.");
                return;
            }

            DersleriListele(dersler);
            Console.WriteLine("\nSilmek istediğiniz dersin numarasını girin:");
            int numara = Convert.ToInt32(Console.ReadLine());

            if (numara >= 1 && numara <= dersler.Count)
            {
                string silinenDers = dersler[numara - 1].Ad;
                dersler.RemoveAt(numara - 1);
                VerileriKaydet(dersler);
                Console.WriteLine($"\n{silinenDers} dersi silindi.");
            }
            else
            {
                Console.WriteLine("\nGeçersiz ders numarası.");
            }
        }

        static void VerileriKaydet(List<Ders> dersler)
        {
            string json = JsonSerializer.Serialize(dersler);
            File.WriteAllText("dersler.json", json);
        }

        static List<Ders> VerileriYukle()
        {
            if (!File.Exists("dersler.json"))
            {
                return new List<Ders>();
            }

            string json = File.ReadAllText("dersler.json");
            return JsonSerializer.Deserialize<List<Ders>>(json) ?? new List<Ders>();
        }
    }
}