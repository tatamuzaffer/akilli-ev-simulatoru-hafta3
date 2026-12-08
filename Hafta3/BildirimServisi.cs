namespace AkilliEvSimulatoru;

public interface IBildirimServisi
{
    void Gonder(string mesaj);
}

public sealed class KonsolBildirimServisi : IBildirimServisi
{
    public void Gonder(string mesaj)
    {
        Console.WriteLine($"[Bildirim] {mesaj}");
    }
}
