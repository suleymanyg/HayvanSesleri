using System.Media;

namespace Soru2_HayvanSesleri;

public abstract class Hayvan
{
    public string Ad { get; }
    public string SesDosyasi { get; set; }   // isteğe bağlı .wav kaydı

    protected Hayvan(string ad) => Ad = ad;

    // Her alt sınıf yazmak zorunda.
    public abstract string SesCikar();

    // Ortak davranış: kayıtlı ses dosyasını çalar.
    public void Cal()
    {
        if (SesDosyasi == null) SystemSounds.Beep.Play();
        else new SoundPlayer(SesDosyasi).Play();
    }
}

public class Kopek : Hayvan
{
    public Kopek(string ad) : base(ad) { }
    public override string SesCikar() => "Hav hav!";
    public override string ToString() => $"Köpek: {Ad}";
}

public class Ordek : Hayvan
{
    public Ordek(string ad) : base(ad) { }
    public override string SesCikar() => "Vak vak!";
    public override string ToString() => $"Ördek: {Ad}";
}
