using UnityEngine;

/// Oyunun sesleri. Hepsi kodla üretilir, dışarıdan ses dosyası kullanılmaz.
/// Ses burada süs değil: tık sıklığı ve bip perdesi, zamanın yavaşlamasını duyurur.
public class Sesler : MonoBehaviour
{
    [Tooltip("İsteğe bağlı: her görevin açıklaması için kendi ses kaydın. Dökümü ekrandaki açıklama metnidir.")]
    public AudioClip[] anlatim = new AudioClip[5];

    AudioSource tiz, kalin, konusma;
    AudioClip bip, tik;

    public bool Acik { get; private set; }

    void Awake()
    {
        Acik = true;
        tiz = Kaynak(0.35f);
        kalin = Kaynak(0.5f);
        konusma = Kaynak(1f);
        bip = SesUret("Bip", 880f, 0.16f, 18f);
        tik = SesUret("Tik", 1200f, 0.05f, 90f);
    }

    AudioSource Kaynak(float duzey)
    {
        AudioSource k = gameObject.AddComponent<AudioSource>();
        k.playOnAwake = false;
        k.volume = duzey;
        return k;
    }

    // Sönümlenen bir sinüs dalgası: sin(2πft) × e^(−sönüm × t)
    static AudioClip SesUret(string ad, float frekans, float sure, float sonum)
    {
        const int hiz = 44100;
        float[] ornek = new float[(int)(hiz * sure)];
        for (int i = 0; i < ornek.Length; i++)
        {
            float t = i / (float)hiz;
            float giris = Mathf.Clamp01(t * 500f);                 // başta patlama sesi olmasın
            float cikis = Mathf.Clamp01((sure - t) * 200f);        // sonda da
            ornek[i] = Mathf.Sin(2f * Mathf.PI * frekans * t) * Mathf.Exp(-sonum * t) * giris * cikis;
        }
        AudioClip c = AudioClip.Create(ad, ornek.Length, 1, hiz, false);
        c.SetData(ornek, 0);
        return c;
    }

    /// Sinyalin frekansı ne kadar düştüyse sesin perdesi de o kadar düşer.
    public void Bip(float frekansOrani)
    {
        tiz.pitch = Mathf.Clamp(frekansOrani, 0.1f, 2f);
        tiz.PlayOneShot(bip);
    }

    public void IstasyonTik() { tiz.pitch = 1.5f; tiz.PlayOneShot(tik); }
    public void GemiTik() { kalin.pitch = 0.5f; kalin.PlayOneShot(tik); }

    public bool AnlatimVar(int gorev) { return anlatim != null && gorev < anlatim.Length && anlatim[gorev] != null; }

    public void Anlat(int gorev)
    {
        konusma.Stop();
        if (!AnlatimVar(gorev)) return;
        konusma.clip = anlatim[gorev];
        konusma.Play();
    }

    public void Sus() { konusma.Stop(); }

    public void AcKapat()
    {
        Acik = !Acik;
        AudioListener.volume = Acik ? 1f : 0f;
    }
}
