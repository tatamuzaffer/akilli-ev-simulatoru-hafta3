namespace AkilliEvSimulatoru;

public abstract class Cihaz(int kimlik, string ad)
{
    public int Kimlik { get; } = kimlik;
    public string Ad { get; } = ad.Trim();
    public bool AcikMi { get; private set; }

    public bool Ac()
    {
        if (AcikMi)
            return false;

        AcikMi = true;
        return true;
    }

    public bool Kapat()
    {
        if (!AcikMi)
            return false;

        AcikMi = false;
        return true;
    }
}

public interface IAyarlanabilir
{
    string AyarAdi { get; }
    string AyarBirimi { get; }
    int EnDusukDeger { get; }
    int EnYuksekDeger { get; }
    int AyarDegeri { get; }
    bool Ayarla(int deger);
}

public sealed class Lamba(int kimlik, string ad) : Cihaz(kimlik, ad), IAyarlanabilir
{
    public string AyarAdi => "Parlaklık";
    public string AyarBirimi => "%";
    public int EnDusukDeger => 0;
    public int EnYuksekDeger => 100;
    public int AyarDegeri { get; private set; } = 50;

    public bool Ayarla(int deger)
    {
        if (deger < EnDusukDeger || deger > EnYuksekDeger)
            return false;

        AyarDegeri = deger;
        return true;
    }
}

public sealed class Klima(int kimlik, string ad) : Cihaz(kimlik, ad), IAyarlanabilir
{
    public string AyarAdi => "Sıcaklık";
    public string AyarBirimi => "°C";
    public int EnDusukDeger => 16;
    public int EnYuksekDeger => 30;
    public int AyarDegeri { get; private set; } = 22;

    public bool Ayarla(int deger)
    {
        if (deger < EnDusukDeger || deger > EnYuksekDeger)
            return false;

        AyarDegeri = deger;
        return true;
    }
}

public sealed class GuvenlikSistemi(int kimlik, string ad) : Cihaz(kimlik, ad)
{
}
