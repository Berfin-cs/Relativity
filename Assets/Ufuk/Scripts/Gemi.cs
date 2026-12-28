using System.Collections.Generic;
using UnityEngine;

/// Geminin hareketi. Kara delik (0,0,0) noktasında, gemi y = 0 düzleminde uçar.
public class Gemi : MonoBehaviour
{
    public enum Mod
    {
        Kilitli,    // olduğu yerde bekler (soru ekranları)
        Serbest,    // yalnızca çekim ve oyuncunun iticileri etki eder
        Aski        // motor çekimi tam dengeler; gemi sadece yaklaşır ya da uzaklaşır
    }

    public Mod mod = Mod.Kilitli;
    public Vector3 hiz;
    public float itici = 1.2f;              // Serbest modda itici ivmesi (birim/s²)
    public float zamanCarpani = 1f;         // uzun yörüngeleri hızlandırmak için
    public bool iticiKilitli;               // görev 2'nin ilk deneyinde oyuncu karışamaz
    public Transform motorIsigi;
    public float motorBoyu = 0.22f;

    public bool IticiAcik { get; private set; }
    public float MotorsuzAci { get; private set; }   // itici kapalıyken taranan açı (derece)

    public float Uzaklik { get { return transform.position.magnitude; } }
    public bool UfukGecildi { get { return Uzaklik < 1.02f * Fizik.R; } }

    public void Yerlestir(float r, Mod yeniMod, float daireselHizKati)
    {
        mod = yeniMod;
        transform.position = new Vector3(r, 0f, 0f);
        hiz = new Vector3(0f, 0f, Fizik.DaireselHiz(r) * daireselHizKati);
        MotorsuzAci = 0f;
        IticiAcik = false;
        iticiKilitli = false;
        zamanCarpani = 1f;
        Yonel();
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime * zamanCarpani;
        IticiAcik = false;
        if (mod == Mod.Serbest) SerbestUcus(dt);
        else if (mod == Mod.Aski) AskidaHareket(dt);
        Yonel();
    }

    void SerbestUcus(float dt)
    {
        // Yavaş bilgisayarda bir karede birkaç fizik adımı çalışır. Ufku geçen gemi, yönetici
        // fark edene kadar beklemeli; yoksa merkeze yakın dev çekimle dışarı fırlar.
        if (UfukGecildi) return;

        Vector3 itme = Vector3.zero;
        if (!iticiKilitli)
        {
            Vector3 ileri = hiz.normalized;
            Vector3 disari = transform.position.normalized;
            if (Girdi.Ileri) itme += ileri;
            if (Girdi.Geri) itme -= ileri;
            if (Girdi.Sag) itme += disari;
            if (Girdi.Sol) itme -= disari;
        }
        IticiAcik = itme.sqrMagnitude > 0.01f;
        itme *= itici;

        // Ufka yakın çekim çok hızlı değiştiği için adımı 10 küçük parçaya bölüyoruz.
        Vector3 onceki = transform.position, x = onceki;
        const int parca = 10;
        for (int i = 0; i < parca; i++)
        {
            Adim(ref x, ref hiz, itme, dt / parca);
            if (x.magnitude < 1.02f * Fizik.R) break;
        }
        transform.position = x;

        if (IticiAcik) MotorsuzAci = 0f;
        else MotorsuzAci += Vector3.Angle(onceki, x);
    }

    // Leapfrog yöntemi: yarım hız adımı, tam konum adımı, yarım hız adımı.
    // Euler'den farkı: yörüngenin enerjisi zamanla kaymaz.
    static void Adim(ref Vector3 x, ref Vector3 v, Vector3 itme, float dt)
    {
        v += (CekimVektoru(x) + itme) * (0.5f * dt);
        x += v * dt;
        v += (CekimVektoru(x) + itme) * (0.5f * dt);
    }

    static Vector3 CekimVektoru(Vector3 x) { return -x.normalized * Fizik.Cekim(x.magnitude); }

    void AskidaHareket(float dt)
    {
        float r = Uzaklik;
        // Ufka yaklaştıkça hareket hassaslaşır, böylece oyuncu ufka kazayla düşmez.
        float adim = (r - Fizik.R) * 0.5f * dt;
        if (Girdi.Ileri) r -= adim;
        if (Girdi.Geri) r += adim;
        r = Mathf.Clamp(r, 1.05f * Fizik.R, 12f * Fizik.R);
        transform.position = transform.position.normalized * r;
        hiz = Vector3.zero;
    }

    void Yonel()
    {
        Vector3 bakis = mod == Mod.Serbest && hiz.sqrMagnitude > 0.01f ? hiz : -transform.position;
        transform.rotation = Quaternion.LookRotation(bakis, Vector3.up);

        if (motorIsigi != null)
        {
            // Askıda durmak bedava değil: ufka yaklaştıkça motor daha çok yanar.
            float guc = mod != Mod.Serbest ? Mathf.Clamp(Mathf.Log10(1f + Fizik.Cekim(Uzaklik)), 0.5f, 2.2f)
                                           : (IticiAcik ? 1.4f : 0.3f);
            motorIsigi.localScale = new Vector3(1f, 1f, 2.5f) * (motorBoyu * guc);
        }
    }

    /// İticiler kapalı kalsa gemi nereye gider? Haritadaki kesik çizgi.
    public void YorungeyiTahminEt(List<Vector3> noktalar)
    {
        noktalar.Clear();
        Vector3 x = transform.position, v = hiz;
        for (int i = 0; i < 1500; i++)
        {
            Adim(ref x, ref v, Vector3.zero, 0.04f);
            if (i % 10 == 0) noktalar.Add(x);
            float r = x.magnitude;
            if (r < 1.05f * Fizik.R || r > 16f * Fizik.R) break;
        }
    }
}
