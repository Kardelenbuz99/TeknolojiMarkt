using System;

abstract class BaseMakine
{
    public DateTime UretimTarihi { get; private set; }
    public string SeriNumarasi { get; set; }
    public string Ad { get; set; }
    public string Aciklama { get; set; }
    public string IsletimSistemi { get; set; }

    protected BaseMakine()
    {
        UretimTarihi = DateTime.Now; // Nesne oluşur oluşmaz atanır
    }

    // Ortak bilgileri yazdırır (override edilecek)
    public virtual void BilgileriYazdir()
    {
        Console.WriteLine("=== Ortak Bilgiler ===");
        Console.WriteLine($"Üretim Tarihi : {UretimTarihi:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"Seri Numarası : {SeriNumarasi}");
        Console.WriteLine($"Ad            : {Ad}");
        Console.WriteLine($"Açıklama      : {Aciklama}");
        Console.WriteLine($"İşletim Sist. : {IsletimSistemi}");
    }

    // Abstraction: her türe göre farklı mesaj
    public abstract void UrunAdiGetir();
}

class Telefon : BaseMakine
{
    public bool TrLisansliMi { get; set; }

    public override void UrunAdiGetir()
    {
        Console.WriteLine($"Telefonunuzun adı ---> {Ad}");
    }

    public override void BilgileriYazdir()
    {
        base.BilgileriYazdir();
        Console.WriteLine("=== Telefona Özel ===");
        Console.WriteLine($"TR Lisanslı mı : {(TrLisansliMi ? "Evet" : "Hayır")}");
    }
}

class Bilgisayar : BaseMakine
{
    private int _usbGirisSayisi;

    public int UsbGirisSayisi
    {
        get => _usbGirisSayisi;
        set
        {
            if (value == 2 || value == 4)
            {
                _usbGirisSayisi = value;
            }
            else
            {
                Console.WriteLine("Uyarı: USB giriş sayısı sadece 2 veya 4 olabilir. -1 olarak atanıyor.");
                _usbGirisSayisi = -1; // Encapsulation kuralı
            }
        }
    }

    public bool BluetoothVarMi { get; set; }

    public override void UrunAdiGetir()
    {
        Console.WriteLine($"Bilgisayarınızın adı ---> {Ad}");
    }

    public override void BilgileriYazdir()
    {
        base.BilgileriYazdir();
        Console.WriteLine("=== Bilgisayara Özel ===");
        Console.WriteLine($"USB Giriş Sayısı : {UsbGirisSayisi}");
        Console.WriteLine($"Bluetooth        : {(BluetoothVarMi ? "Var" : "Yok")}");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n--- Ürün Üretim Menüsü ---");
            Console.WriteLine("Telefon üretmek için: 1");
            Console.WriteLine("Bilgisayar üretmek için: 2");
            Console.Write("Seçiminiz: ");
            var secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    var tel = new Telefon();
                    DoldurOrtakBilgiler(tel);

                    tel.TrLisansliMi = OkuBool("TR Lisanslı mı? (E/H): ");
                    SonlandirVeYazdir(tel);
                    break;

                case "2":
                    var pc = new Bilgisayar();
                    DoldurOrtakBilgiler(pc);

                    pc.UsbGirisSayisi = OkuInt("USB giriş sayısı (2 veya 4): ");
                    pc.BluetoothVarMi = OkuBool("Bluetooth var mı? (E/H): ");
                    SonlandirVeYazdir(pc);
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim. Lütfen 1 ya da 2 giriniz.");
                    continue;
            }

            if (!OkuBool("\nBaşka bir ürün üretmek ister misiniz? (E/H): "))
            {
                Console.WriteLine("İyi günler! 👋");
                break;
            }
        }
    }

    // Ortak alanları doldurur
    static void DoldurOrtakBilgiler(BaseMakine urun)
    {
        urun.SeriNumarasi = OkuZorunlu("Seri Numarası: ");
        urun.Ad = OkuZorunlu("Ad: ");
        urun.Aciklama = OkuOpsiyonel("Açıklama (boş bırakılabilir): ");
        urun.IsletimSistemi = OkuZorunlu("İşletim Sistemi: ");
    }

    static void SonlandirVeYazdir(BaseMakine urun)
    {
        Console.WriteLine("\nÜrün başarıyla üretildi! ✅\n");
        urun.UrunAdiGetir();
        urun.BilgileriYazdir();
    }

    // ---- Giriş yardımcıları ----
    static string OkuZorunlu(string mesaj)
    {
        string? deger;
        do
        {
            Console.Write(mesaj);
            deger = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(deger));
        return deger.Trim();
    }

    static string OkuOpsiyonel(string mesaj)
    {
        Console.Write(mesaj);
        return (Console.ReadLine() ?? "").Trim();
    }

    static bool OkuBool(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            var girdi = (Console.ReadLine() ?? "").Trim().ToLower();
            if (girdi == "e" || girdi == "evet") return true;
            if (girdi == "h" || girdi == "hayır" || girdi == "hayir") return false;
            Console.WriteLine("Lütfen 'E' (Evet) veya 'H' (Hayır) giriniz.");
        }
    }

    static int OkuInt(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            var girdi = Console.ReadLine();
            if (int.TryParse(girdi, out var sayi))
                return sayi;
            Console.WriteLine("Lütfen sayısal bir değer giriniz.");
        }
    }
}
