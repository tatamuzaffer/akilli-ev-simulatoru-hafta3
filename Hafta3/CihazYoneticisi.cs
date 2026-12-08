namespace AkilliEvSimulatoru;

public sealed class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = [];
    private readonly IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
    }

    public string? Ekle(Cihaz cihaz)
    {
        if (cihaz.Kimlik <= 0)
            return "Cihaz kimliği pozitif bir tam sayı olmalı.";

        if (cihaz.Ad.Length == 0)
            return "Cihaz adı boş bırakılamaz.";

        if (Bul(cihaz.Kimlik) is not null)
            return $"{cihaz.Kimlik} kimliği zaten kullanılıyor.";

        cihazlar.Add(cihaz);
        bildirimServisi.Gonder($"{cihaz.Ad} eklendi.");
        return null;
    }

    public Cihaz? Bul(int kimlik) => cihazlar.Find(cihaz => cihaz.Kimlik == kimlik);

    public IReadOnlyList<Cihaz> Listele() => cihazlar.AsReadOnly();

    public string? Ac(int kimlik)
    {
        Cihaz? cihaz = Bul(kimlik);
        if (cihaz is null)
            return $"{kimlik} kimlikli cihaz bulunamadı.";

        if (!cihaz.Ac())
            return $"{cihaz.Ad} zaten açık.";

        bildirimServisi.Gonder($"{cihaz.Ad} açıldı.");
        return null;
    }

    public string? Kapat(int kimlik)
    {
        Cihaz? cihaz = Bul(kimlik);
        if (cihaz is null)
            return $"{kimlik} kimlikli cihaz bulunamadı.";

        if (!cihaz.Kapat())
            return $"{cihaz.Ad} zaten kapalı.";

        bildirimServisi.Gonder($"{cihaz.Ad} kapatıldı.");
        return null;
    }

    public string? Ayarla(int kimlik, int deger)
    {
        Cihaz? cihaz = Bul(kimlik);
        if (cihaz is null)
            return $"{kimlik} kimlikli cihaz bulunamadı.";

        if (cihaz is not IAyarlanabilir ayarlanabilir)
            return $"{cihaz.Ad} ayarlanamıyor.";

        if (!ayarlanabilir.Ayarla(deger))
            return $"Değer {ayarlanabilir.EnDusukDeger} ile {ayarlanabilir.EnYuksekDeger} arasında olmalı.";

        bildirimServisi.Gonder($"{cihaz.Ad} için {ayarlanabilir.AyarAdi.ToLowerInvariant()} {ayarlanabilir.AyarDegeri} {ayarlanabilir.AyarBirimi} olarak ayarlandı.");
        return null;
    }
}
