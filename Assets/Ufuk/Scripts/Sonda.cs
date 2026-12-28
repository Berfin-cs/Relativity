using UnityEngine;

/// Bırakıldığı yerden kara deliğe serbest düşen, uzaktan izlenen sonda.
public class Sonda : MonoBehaviour
{
    public Renderer govde;
    public Transform kamera;

    public bool Dusuyor { get; private set; }
    public float Uzaklik { get; private set; }
    public float KendiSaati { get; private set; }     // sondanın içindeki saat
    public float IstasyonSaati { get; private set; }  // uzaktaki saat
    public float RenkOrani { get; private set; }      // görülen / yayılan frekans

    float r0;
    Vector3 yon;
    MaterialPropertyBlock blok;

    public void Birak(Vector3 konum)
    {
        gameObject.SetActive(true);
        r0 = konum.magnitude;
        yon = konum.normalized;
        Uzaklik = r0 * 0.9999f;     // hız tam r0'da sıfır; küçük bir dürtü gerekiyor
        KendiSaati = IstasyonSaati = 0f;
        RenkOrani = Fizik.ZamanOrani(r0);
        Dusuyor = true;
        Ciz();
    }

    public void Kaldir() { Dusuyor = false; gameObject.SetActive(false); }

    void FixedUpdate()
    {
        if (!Dusuyor) return;
        const int parca = 10;
        float dt = Time.fixedDeltaTime / parca;
        for (int i = 0; i < parca; i++)
        {
            KendiSaati += Fizik.SondaSaatOrani(Uzaklik, r0) * dt;
            Uzaklik += Fizik.SondaHizi(Uzaklik, r0) * dt;
        }
        IstasyonSaati += Time.fixedDeltaTime;
        RenkOrani = Fizik.SondaRenkOrani(Uzaklik, r0);
        Ciz();
    }

    void Ciz()
    {
        transform.position = yon * Uzaklik;
        if (kamera != null)   // uzaklaşınca kaybolmasın: ekranda hep aynı boyda görünür
            transform.localScale = Vector3.one * Mathf.Max(0.12f, (kamera.position - transform.position).magnitude * 0.022f);
        if (govde == null) return;
        if (blok == null) blok = new MaterialPropertyBlock();
        Color c = IsikRengi(RenkOrani);
        blok.SetColor("_Color", c);       // Built-in
        blok.SetColor("_BaseColor", c);   // URP
        govde.SetPropertyBlock(blok);
    }

    /// Işık kızardıkça: mavi-beyaz → sarı → kırmızı → kızılötesi (görünmez)
    public static Color IsikRengi(float oran)
    {
        if (oran > 0.7f) return Color.Lerp(new Color(1f, 0.9f, 0.35f), new Color(0.75f, 0.9f, 1f), (oran - 0.7f) / 0.3f);
        if (oran > 0.4f) return Color.Lerp(new Color(1f, 0.15f, 0.05f), new Color(1f, 0.9f, 0.35f), (oran - 0.4f) / 0.3f);
        return Color.Lerp(new Color(0f, 0f, 0f), new Color(1f, 0.15f, 0.05f), oran / 0.4f);
    }
}
