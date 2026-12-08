using System.Text;

namespace AkilliEvSimulatoru;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        var yonetici = new CihazYoneticisi(new KonsolBildirimServisi());

        while (true)
        {
            Console.WriteLine("""

                Akıllı Ev Simülatörü
                1. Cihaz ekle
                2. Cihazları listele
                3. Cihaz aç
                4. Cihaz kapat
                5. Cihaz ayarla
                0. Çıkış
                """);
            Console.Write("Seçiminiz: ");

            string? secim = Console.ReadLine()?.Trim();
            switch (secim)
            {
                case null:
                case "0":
                    return;
                case "1":
                    CihazEkle(yonetici);
                    break;
                case "2":
                    CihazlariGoster(yonetici.Listele());
                    break;
                case "3":
                case "4":
                    if (TamSayiOku("Cihaz kimliği: ") is int kimlik)
                        HatayiGoster(secim == "3" ? yonetici.Ac(kimlik) : yonetici.Kapat(kimlik));
                    break;
                case "5":
                    CihaziAyarla(yonetici);
                    break;
                default:
                    HatayiGoster("Geçerli bir menü seçeneği girin.");
                    break;
            }
        }
    }

    private static void CihazEkle(CihazYoneticisi yonetici)
    {
        Console.Write("Cihaz türü (1. Lamba, 2. Klima, 3. Güvenlik Sistemi): ");
        string? tur = Console.ReadLine()?.Trim();
        if (tur is null)
            return;

        if (tur is not ("1" or "2" or "3"))
        {
            HatayiGoster("Geçerli bir cihaz türü girin.");
            return;
        }

        if (TamSayiOku("Cihaz kimliği: ") is not int kimlik)
            return;

        Console.Write("Cihaz adı: ");
        string? ad = Console.ReadLine();
        if (ad is null)
            return;

        Cihaz cihaz = tur switch
        {
            "1" => new Lamba(kimlik, ad),
            "2" => new Klima(kimlik, ad),
            _ => new GuvenlikSistemi(kimlik, ad)
        };
        HatayiGoster(yonetici.Ekle(cihaz));
    }

    private static void CihazlariGoster(IReadOnlyList<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Henüz cihaz eklenmedi.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            string tur = cihaz is GuvenlikSistemi ? "Güvenlik Sistemi" : cihaz.GetType().Name;
            string durum = cihaz.AcikMi ? "Açık" : "Kapalı";
            Console.Write($"{cihaz.Kimlik} | {cihaz.Ad} ({tur}) | {durum}");

            if (cihaz is IAyarlanabilir ayarlanabilir)
                Console.Write($" | {ayarlanabilir.AyarAdi}: {ayarlanabilir.AyarDegeri} {ayarlanabilir.AyarBirimi}");

            Console.WriteLine();
        }
    }

    private static void CihaziAyarla(CihazYoneticisi yonetici)
    {
        if (TamSayiOku("Cihaz kimliği: ") is not int kimlik)
            return;

        Cihaz? cihaz = yonetici.Bul(kimlik);
        if (cihaz is null)
        {
            HatayiGoster($"{kimlik} kimlikli cihaz bulunamadı.");
            return;
        }

        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            HatayiGoster($"{cihaz.Ad} ayarlanamıyor.");
            return;
        }

        string istem = $"{ayarlanabilir.AyarAdi} ({ayarlanabilir.EnDusukDeger}–{ayarlanabilir.EnYuksekDeger} {ayarlanabilir.AyarBirimi}): ";
        if (TamSayiOku(istem) is int deger)
            HatayiGoster(yonetici.Ayarla(kimlik, deger));
    }

    private static int? TamSayiOku(string istem)
    {
        Console.Write(istem);
        string? girdi = Console.ReadLine();
        if (int.TryParse(girdi, out int sayi))
            return sayi;

        if (girdi is not null)
            HatayiGoster("Tam sayı girin.");

        return null;
    }

    private static void HatayiGoster(string? hata)
    {
        if (hata is not null)
            Console.WriteLine($"[Uyarı] {hata}");
    }
}
