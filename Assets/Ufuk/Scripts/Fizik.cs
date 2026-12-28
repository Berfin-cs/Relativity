using UnityEngine;

/// Oyunun bütün fiziği burada. Başka dosyada formül yok.
/// Uzunluk birimi: olay ufkunun yarıçapı R = 10 Unity birimi.
public static class Fizik
{
    public const float R = 10f;                 // olay ufku yarıçapı (birim)
    public const float C = 18f;                 // oyundaki ışık hızı (birim/saniye)
    public const float GM = C * C * R / 2f;     // R = 2GM/c² denkleminden GM

    public const float KararliSinir = 3f * R;   // bunun içinde kararlı yörünge yok (ISCO)
    public const float KmBasinaKutle = 3f;      // 1 Güneş kütlesi ≈ 3 km ufuk yarıçapı

    public static float UfukKm(float gunesKutlesi) { return KmBasinaKutle * gunesKutlesi; }

    // --- GEMİ: Paczyński–Wiita modeli (Newton çekiminin düzeltilmiş hâli) ---
    // a = GM / (r − R)²
    public static float Cekim(float r)
    {
        float d = Mathf.Max(r - R, 0.01f);
        return GM / (d * d);
    }

    // Dairesel yörüngede v²/r = a olmalı. Buradan v = √(a·r)
    public static float DaireselHiz(float r) { return Mathf.Sqrt(Cekim(r) * r); }

    // --- ZAMAN: Schwarzschild çözümü, sabit duran gözlemci ---
    // gemi süresi = istasyon süresi × √(1 − R/r)
    public static float ZamanOrani(float r)
    {
        return r <= R ? 0f : Mathf.Sqrt(1f - R / r);
    }

    // --- SİNYAL: dışarı doğru giden ışığın, uzaktan ölçülen hızı ---
    // dr/dt = c (1 − R/r).  Ufukta sıfır, ufkun içinde negatif.
    public static float IsikHizi(float r) { return C * (1f - R / r); }

    // --- SONDA: r0'da durgun bırakılıp serbest düşen cisim (tam Schwarzschild) ---
    // E = √(1 − R/r0) düşüş boyunca değişmez.
    // Uzaktan görülen hız: dr/dt = −c (f/E) √(E² − f),  f = 1 − R/r
    public static float SondaHizi(float r, float r0)
    {
        float f = 1f - R / r;
        float E = ZamanOrani(r0);
        return -C * f / E * Mathf.Sqrt(Mathf.Max(E * E - f, 0f));
    }

    // Sondanın kendi saatinin, istasyon saatine oranı: f / E
    public static float SondaSaatOrani(float r, float r0) { return (1f - R / r) / ZamanOrani(r0); }

    // Uzakta görülen frekans / sondanın yaydığı frekans. 1'den küçükse ışık kızarmıştır.
    public static float SondaRenkOrani(float r, float r0)
    {
        float f = 1f - R / r;
        float E = ZamanOrani(r0);
        return f / (E + Mathf.Sqrt(Mathf.Max(E * E - f, 0f)));
    }

    // Kara deliğin gölgesi gökyüzünde kaç derecelik yarıçap kaplıyor? (sabit gözlemci)
    public static float GolgeAcisi(float r)
    {
        float s = 1.5f * Mathf.Sqrt(3f) * (R / r) * ZamanOrani(r);
        float aci = Mathf.Asin(Mathf.Clamp01(s)) * Mathf.Rad2Deg;
        return r < 1.5f * R ? 180f - aci : aci;
    }
}
