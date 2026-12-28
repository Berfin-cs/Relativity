using System.Collections.Generic;
using UnityEngine;

/// Oyunun akışı. Her görev aynı üç adımdan geçer:
/// TAHMİN et → DENEYİ yap → AÇIKLAMAYI oku.
/// (Fen eğitimindeki Tahmin–Gözlem–Açıklama yöntemi)
public class GorevYoneticisi : MonoBehaviour
{
    public enum Asama { Giris, Tahmin, Deney, Gerekce, Aciklama, Rapor }
    public const int GorevSayisi = 5;
    const int SonGorev = GorevSayisi - 1;   // ipucusuz, yeni örnekli bağımsız görev

    /// Rapor ekranında gösterilen, her görevin öğrenme kaydı.
    public class Kayit
    {
        public string tahmin = "–";
        public bool ilkTahminDogru;
        public int ilkSecim = -1;       // çoktan seçmeli sorularda ilk işaretlenen
        public int deneme;
        public int ipucu;               // açılan ipucu sayısı
    }

    [Header("Sahnedeki parçalar")]
    public Gemi gemi;
    public Sonda sonda;
    public KameraTakip kamera;
    public Halka halka;
    public Halka sinyalIc;
    public Halka sinyalDis;
    public Material gokyuzu;
    public Sesler ses;

    [Header("Ayarlar")]
    public float saatinSuresi = 5f;     // oyundaki 1 "saat" kaç saniye sürsün

    // Arayüzün okuduğu durum
    public Asama asama = Asama.Giris;
    public bool destekli = true;        // oyuncunun baştan seçtiği destek düzeyi
    public int gorev;                   // 0..4
    public int altAdim;                 // görev içindeki küçük adımlar
    public float gunesKutlesi = 10f;
    public float kaydirici = 60f;       // sayısal tahmin (km ya da R)
    public int secim = -1;              // çoktan seçmeli tahmin
    public string mesaj = "";
    public float gemiSaati, istasyonSaati;   // saniye
    public bool olcumVar;
    public float sinyalIcR, sinyalDisR;
    public int gerekceDeneme;
    public readonly Kayit[] kayitlar = new Kayit[GorevSayisi];
    public readonly List<Vector3> tahminiYorunge = new List<Vector3>();
    public readonly List<Vector3> iz = new List<Vector3>();
    public readonly List<Vector2> olcumler = new List<Vector2>();      // (r/R, gemi/istasyon oranı)
    public readonly List<Vector2> sondaIstasyon = new List<Vector2>(); // (istasyon saati, r/R)
    public readonly List<Vector2> sondaKendi = new List<Vector2>();    // (sonda saati, r/R)

    public bool BukulmeAcik { get; private set; }
    public int Kalite { get; private set; }
    public float IlkUfukKm { get; private set; }   // raporda gösterilir

    static readonly int BukulmeId = Shader.PropertyToID("_Bukulme");
    static readonly int AdimId = Shader.PropertyToID("_AdimBoyu");
    static readonly float[] AdimBoylari = { 0.2f, 0.14f, 0.09f };
    public static readonly string[] KaliteAdlari = { "düşük", "orta", "yüksek" };

    float sayac, izSayaci, tusSuresi, tusBirikim;
    bool hataYapildi;

    void Awake()
    {
        for (int i = 0; i < GorevSayisi; i++) kayitlar[i] = new Kayit();
    }

    void Start()
    {
        BukulmeAcik = true;
        Kalite = 1;
        GorunumuUygula();
        BastanBasla();
    }

    // Materyal dosyasını editörde kalıcı değiştirmemek için çıkışta ilk hâline alıyoruz.
    void OnDestroy()
    {
        BukulmeAcik = true;
        Kalite = 1;
        GorunumuUygula();
    }

    void GorunumuUygula()
    {
        if (gokyuzu == null) return;
        gokyuzu.SetFloat(BukulmeId, BukulmeAcik ? 1f : 0f);
        gokyuzu.SetFloat(AdimId, AdimBoylari[Kalite]);
    }

    public void BastanBasla()
    {
        asama = Asama.Giris;
        gorev = 0;
        for (int i = 0; i < kayitlar.Length; i++) kayitlar[i] = new Kayit();
        SahneyiTemizle();
        gemi.Yerlestir(12f * Fizik.R, Gemi.Mod.Kilitli, 0f);
        kamera.Sifirla();
    }

    void SahneyiTemizle()
    {
        halka.Gizle();
        sinyalIc.Gizle();
        sinyalDis.Gizle();
        sonda.Kaldir();
        olcumVar = false;
        gemiSaati = istasyonSaati = 0f;
        iz.Clear();
        tahminiYorunge.Clear();
        olcumler.Clear();
        sondaIstasyon.Clear();
        sondaKendi.Clear();
        mesaj = "";
        sayac = 0f;
        hataYapildi = false;
        if (ses != null) ses.Sus();
    }

    // ------------------------------------------------------------ TAHMİN
    public void GoreveBasla(int no)
    {
        gorev = no;
        asama = Asama.Tahmin;
        altAdim = 0;
        secim = -1;
        SahneyiTemizle();
        float[] baslangic = { 12f, 5f, 5f, 5f, 5f };
        gemi.Yerlestir(baslangic[no] * Fizik.R, Gemi.Mod.Kilitli, 0f);
        kamera.Sifirla();

        if (no == 0)
        {
            float[] kutleler = { 7f, 10f, 15f, 21f };
            gunesKutlesi = kutleler[Random.Range(0, kutleler.Length)];
            IlkUfukKm = Fizik.UfukKm(gunesKutlesi);
            kaydirici = 80f;
        }
        if (no == 2) kaydirici = 3f;
        if (no == SonGorev)
        {
            gunesKutlesi = 8f;
            kaydirici = 60f;
            gerekceDeneme = 0;
        }
    }

    // --- Sayısal tahmin: kaydırıcının sınırları ve adımı ---
    public bool TahminKm { get { return gorev == 0 || gorev == SonGorev; } }
    public float KaydiriciAlt { get { return TahminKm ? 5f : 1.05f; } }
    public float KaydiriciUst { get { return TahminKm ? 100f : 5f; } }
    public float KaydiriciAdim { get { return gorev == 0 ? 1f : gorev == SonGorev ? 0.5f : 0.01f; } }

    public void KaydiriciyiAyarla(float deger)
    {
        float adim = KaydiriciAdim;
        kaydirici = Mathf.Clamp(Mathf.Round(deger / adim) * adim, KaydiriciAlt, KaydiriciUst);
    }

    /// Sayısal tahminin oyundaki uzaklığı (Unity birimi)
    public float TahminR
    {
        get { return TahminKm ? kaydirici / Fizik.UfukKm(gunesKutlesi) * Fizik.R : kaydirici * Fizik.R; }
    }

    // Ok tuşları: kısa basış bir adım, basılı tutunca hızlanır.
    void KlavyeyleAyarla(float dt)
    {
        int yon = (Girdi.Sag ? 1 : 0) - (Girdi.Sol ? 1 : 0);
        if (yon == 0) { tusSuresi = 0f; tusBirikim = 0f; return; }
        if (tusSuresi == 0f) KaydiriciyiAyarla(kaydirici + yon * KaydiriciAdim);
        tusSuresi += dt;
        if (tusSuresi < 0.35f) return;
        tusBirikim += dt * (15f + 45f * tusSuresi);
        int adimlar = Mathf.FloorToInt(tusBirikim);
        tusBirikim -= adimlar;
        if (adimlar > 0) KaydiriciyiAyarla(kaydirici + yon * adimlar * KaydiriciAdim);
    }

    // ------------------------------------------------------------ DESTEK
    // Destekli düzeyde ipucu hep açık. Bağımsız düzeyde ancak ilk hatadan sonra.
    public bool IpucuVar
    {
        get
        {
            bool dogruAsama = asama == Asama.Tahmin || asama == Asama.Deney;
            return dogruAsama && Metinler.Ipucu[gorev].Length > 0 && (destekli || hataYapildi);
        }
    }
    public int AcikIpucu { get { return kayitlar[gorev].ipucu; } }

    public void IpucuIste()
    {
        if (IpucuVar && AcikIpucu < Metinler.Ipucu[gorev].Length) kayitlar[gorev].ipucu++;
    }

    public bool YolGorunur { get { return destekli || hataYapildi; } }

    /// Oyuncu tahminini onayladı: kaydet ve deneyi kur.
    public void TahminiOnayla(string yazi, bool dogru)
    {
        Kayit k = kayitlar[gorev];
        k.deneme++;
        if (k.deneme == 1) { k.tahmin = yazi; k.ilkTahminDogru = dogru; k.ilkSecim = secim; }

        if (gorev == SonGorev && TahminR < 1.05f * Fizik.R)
        {
            mesaj = "Bu uzaklık ufkun içinde ya da tam sınırında. Oradan geri dönemezsin. Önce bu kara deliğin ufkunu hesapla.";
            return;
        }

        asama = Asama.Deney;
        mesaj = "";
        sayac = 0f;

        if (gorev == 0) SinyalleriGonder();
        if (gorev == 1) YorungeDeneyi(0);
        if (gorev == 2 || gorev == SonGorev)
        {
            gemi.mod = Gemi.Mod.Aski;
            halka.Goster(TahminR, new Color(1f, 0.72f, 0.3f, 0.9f), 0.05f, Vector3.up);
            mesaj = "Turuncu halka senin tahminin. Oraya in ve ölçümü başlat.";
        }
        if (gorev == 3)
        {
            gemi.mod = Gemi.Mod.Aski;
            mesaj = "Sondayı bırakmak için boşluk tuşuna bas.";
        }
    }

    /// Tahminin doğru olup olmadığını yalnızca burası bilir.
    public bool TahminDogruMu()
    {
        if (gorev == 0) return SinyalSiniriIcerde(TahminR);
        if (gorev == 1) return secim == 3;
        if (gorev == 3) return secim == 1;
        return TahminR > Fizik.R && OlcumTuttu(1f / Fizik.ZamanOrani(TahminR));
    }

    // İstasyonda kaç saat geçmeli ve ne kadar sapma kabul?
    public float HedefSaat { get { return gorev == SonGorev ? 3f : 2f; } }
    bool OlcumTuttu(float saat) { return Mathf.Abs(saat - HedefSaat) <= (gorev == SonGorev ? 0.2f : 0.1f); }

    // ------------------------------------------------------------ DENEY
    void Update()
    {
        if (Girdi.Bukulme) { BukulmeAcik = !BukulmeAcik; GorunumuUygula(); }
        if (Girdi.Kalite) { Kalite = (Kalite + 1) % 3; GorunumuUygula(); }

        float dt = Time.deltaTime;
        if (asama == Asama.Tahmin && Metinler.Secenek[gorev] == null) KlavyeyleAyarla(dt);
        if (asama != Asama.Deney) return;
        if (gorev == 0) SinyalDeneyi(dt);
        if (gorev == 1) YorungeyiIzle(dt);
        if (gorev == 2 || gorev == SonGorev) ZamanDeneyi(dt);
        if (gorev == 3) SondaDeneyi(dt);
    }

    // --- Görev 1: iki ışık sinyali, halkanın %5 içinden ve %5 dışından ---
    static bool SinyalSiniriIcerde(float halkaR)
    {
        return halkaR * 0.95f <= Fizik.R && halkaR * 1.05f > Fizik.R;
    }

    void SinyalleriGonder()
    {
        sinyalIcR = TahminR * 0.95f;
        sinyalDisR = TahminR * 1.05f;
        halka.Goster(TahminR, new Color(1f, 0.72f, 0.3f, 0.95f), 0.5f, gemi.transform.position.normalized);
        mesaj = "Halkanın hemen içinden ve hemen dışından birer ışık sinyali yola çıktı.";
    }

    void SinyalDeneyi(float dt)
    {
        const float hedef = 9f * Fizik.R;
        bool icYolda = sinyalIcR < hedef, disYolda = sinyalDisR < hedef;
        sinyalIcR = SinyaliIlerlet(sinyalIcR, dt, hedef);
        sinyalDisR = SinyaliIlerlet(sinyalDisR, dt, hedef);
        if (icYolda && sinyalIcR >= hedef || disYolda && sinyalDisR >= hedef) ses.Bip(1f);
        SinyaliCiz(sinyalIc, sinyalIcR, new Color(1f, 0.35f, 0.3f, 0.95f));
        SinyaliCiz(sinyalDis, sinyalDisR, new Color(0.45f, 0.85f, 1f, 0.95f));

        bool icBitti = sinyalIcR >= hedef || sinyalIcR < 0.6f * Fizik.R;
        bool disBitti = sinyalDisR >= hedef || sinyalDisR < 0.6f * Fizik.R;
        sayac += dt;
        if (sayac < 3f) return;     // oyuncu ne olduğunu görebilsin
        if ((!icBitti || !disBitti) && sayac < 14f) return;

        bool icDondu = sinyalIcR >= hedef, disDondu = sinyalDisR >= hedef;
        if (!icDondu && disDondu) { DeneyBitti(); return; }

        // Yanlış: ne olduğunu söyle, cevabı verme.
        asama = Asama.Tahmin;
        hataYapildi = true;
        sinyalIc.Gizle();
        sinyalDis.Gizle();
        mesaj = icDondu
            ? "İki sinyal de döndü. Halkan ufkun dışında kaldı, sınır daha içeride."
            : "İki sinyal de dönmedi. Halkan ufkun içinde kaldı, sınır daha dışarıda.";
        mesaj += Metinler.UfukYanilgisi(kaydirici, gunesKutlesi);
    }

    static float SinyaliIlerlet(float r, float dt, float hedef)
    {
        for (int i = 0; i < 10 && r < hedef && r > 0.6f * Fizik.R; i++) r += Fizik.IsikHizi(r) * dt / 10f;
        return r;
    }

    // Ufuk aslında bir küre. Çemberi gemiye dönük çizince kürenin dış çizgisi gibi görünür.
    void SinyaliCiz(Halka h, float r, Color renk)
    {
        if (r < 0.6f * Fizik.R) h.Gizle();
        else h.Goster(r, renk, 0.35f, gemi.transform.position.normalized);
    }

    // --- Görev 2: yörünge ---
    // altAdim 0: 2,5R'de motor kilitli, düşüşü izle.  altAdim 1: 5R'de sen uçur.
    void YorungeDeneyi(int adim)
    {
        altAdim = adim;
        iz.Clear();
        sayac = 0f;
        gemi.Yerlestir(adim == 0 ? 2.5f * Fizik.R : 5f * Fizik.R, Gemi.Mod.Serbest, adim == 0 ? 0.99f : 0.88f);
        gemi.iticiKilitli = adim == 0;
        gemi.zamanCarpani = adim == 0 ? 1f : 1.6f;
        kamera.Sifirla();
        mesaj = adim == 0
            ? "2,5R'desin, hızın neredeyse tam yörünge hızı. Motor kapalı. Ne olacak?"
            : "Şimdi 5R'desin ama hızın düşük. Yörüngeyi düzelt, sonra motora dokunma.";
    }

    void YorungeyiIzle(float dt)
    {
        izSayaci -= dt;
        if (izSayaci <= 0f)
        {
            izSayaci = 0.1f;
            iz.Add(gemi.transform.position);
            if (iz.Count > 260) iz.RemoveAt(0);
            gemi.YorungeyiTahminEt(tahminiYorunge);
            if (altAdim == 1 && YolGorunur) YolGoster();
        }

        float r = gemi.Uzaklik;
        if (altAdim == 0)
        {
            if (!gemi.UfukGecildi) return;
            YorungeDeneyi(1);
            mesaj = "%1'lik hız eksiği yetti, ufka düştün. Şimdi 5R'desin ve hızın yine düşük.\nYörüngeyi düzelt, sonra motora dokunma.";
            return;
        }

        if (gemi.UfukGecildi || r > 15f * Fizik.R)
        {
            bool dustu = gemi.UfukGecildi;
            kayitlar[1].deneme++;
            hataYapildi = true;
            YorungeDeneyi(1);
            mesaj = dustu
                ? "Ufku geçtin. Hızın düşüktü: W ile yörünge yönünde hızlan."
                : "Kara delikten uzaklaşıp gittin. Hızın fazlaydı: S ile yavaşla.";
            return;
        }
        if (gemi.MotorsuzAci >= 360f && r > Fizik.KararliSinir) DeneyBitti();
    }

    // Tahmin çizgisinin nereye gittiğine bakıp oyuncuya ipucu verir.
    void YolGoster()
    {
        sayac += 0.1f;
        if (sayac < 5f && !gemi.IticiAcik) return;   // önce görev yazısı okunabilsin
        float son = tahminiYorunge.Count > 0 ? tahminiYorunge[tahminiYorunge.Count - 1].magnitude : gemi.Uzaklik;
        if (son < 1.3f * Fizik.R) mesaj = "Mavi çizgi ufka gidiyor. W ile biraz hızlan.";
        else if (son > 14f * Fizik.R) mesaj = "Mavi çizgi uzaya açılıyor. S ile biraz yavaşla.";
        else mesaj = "Yörüngen kapanıyor. Artık motora dokunma ve turu tamamla.";
        if (sayac < 5f) sayac = 5f;
    }

    // --- Görev 3 ve 5: iki saat ---
    void ZamanDeneyi(float dt)
    {
        if (!olcumVar)
        {
            if (Girdi.Bosluk)
            {
                olcumVar = true;
                gemiSaati = istasyonSaati = 0f;
                gemi.mod = Gemi.Mod.Kilitli;
                mesaj = "Ölçüm sürüyor: gemide 1 saat dolana kadar yerinde kal.";
            }
            return;
        }

        // İstasyonda dt kadar süre geçerken gemide dt × √(1 − R/r) geçer.
        float tik = saatinSuresi / 10f;
        if (Gecti(istasyonSaati, istasyonSaati + dt, tik)) ses.IstasyonTik();
        istasyonSaati += dt;
        float gemiDt = dt * Fizik.ZamanOrani(gemi.Uzaklik);
        if (Gecti(gemiSaati, gemiSaati + gemiDt, tik)) ses.GemiTik();
        gemiSaati += gemiDt;
        if (gemiSaati < saatinSuresi) return;

        // Son karede taşan kısmı geri al ki sonuç kare hızına bağlı olmasın.
        float fazla = gemiSaati - saatinSuresi;
        gemiSaati = saatinSuresi;
        istasyonSaati -= fazla / Fizik.ZamanOrani(gemi.Uzaklik);

        float sonuc = istasyonSaati / saatinSuresi;
        float rBoluR = gemi.Uzaklik / Fizik.R;
        olcumler.Add(new Vector2(rBoluR, 1f / sonuc));
        if (OlcumTuttu(sonuc))
        {
            if (gorev != SonGorev) { DeneyBitti(); return; }
            asama = Asama.Gerekce;      // son görevde ölçüm yetmez, gerekçe de gerekir
            secim = -1;
            mesaj = "";
            return;
        }

        olcumVar = false;
        gemi.mod = Gemi.Mod.Aski;
        kayitlar[gorev].deneme++;
        hataYapildi = true;
        string yanilgi = Metinler.ZamanYanilgisi(rBoluR, HedefSaat);
        mesaj = "İstasyonda " + Yazi(sonuc, 2) + " saat geçti. " + (yanilgi.Length > 0 ? yanilgi
              : (sonuc < HedefSaat ? "Zaman yeterince yavaşlamadı, ufka yaklaş." : "Zaman fazla yavaşladı, ufuktan uzaklaş."));
    }

    // Sayaç bu karede bir aralığı (ör. her 0,5 saniyeyi) aştı mı?
    static bool Gecti(float once, float sonra, float aralik)
    {
        return Mathf.FloorToInt(once / aralik) != Mathf.FloorToInt(sonra / aralik);
    }

    public void GerekceyiOnayla()
    {
        gerekceDeneme++;
        if (secim == Metinler.DogruGerekce) { DeneyBitti(); return; }
        mesaj = Metinler.GerekceYorumu[secim];
        secim = -1;
    }

    // --- Görev 4: sonda ---
    void SondaDeneyi(float dt)
    {
        if (!sonda.Dusuyor)
        {
            if (Girdi.Bosluk)
            {
                gemi.mod = Gemi.Mod.Kilitli;
                sonda.Birak(gemi.transform.position);
                mesaj = "Sonda düşüyor. İki saate ve sondanın rengine bak.";
            }
            return;
        }
        // Sonda kendi saatine göre hep eşit aralıkla sinyal yollar. Aralığın açılmasını biz duyarız.
        if (Gecti(gemiSaati, sonda.KendiSaati, 0.4f)) ses.Bip(sonda.RenkOrani);
        gemiSaati = sonda.KendiSaati;
        istasyonSaati = sonda.IstasyonSaati;
        izSayaci -= dt;
        if (izSayaci <= 0f)
        {
            izSayaci = 0.15f;
            sondaIstasyon.Add(new Vector2(istasyonSaati, sonda.Uzaklik / Fizik.R));
            sondaKendi.Add(new Vector2(gemiSaati, sonda.Uzaklik / Fizik.R));
        }
        if (sonda.RenkOrani > 0.02f) return;

        mesaj = "Işık söndü. İstasyon saati akıyor, sondanın saati duruyor.";
        sayac += dt;
        if (sayac > 5f) DeneyBitti();
    }

    // ------------------------------------------------------------ AÇIKLAMA
    void DeneyBitti()
    {
        asama = Asama.Aciklama;
        mesaj = "";
        gemi.mod = Gemi.Mod.Kilitli;
        ses.Anlat(gorev);
    }

    public void Devam()
    {
        if (gorev < SonGorev) GoreveBasla(gorev + 1);
        else { SahneyiTemizle(); gemi.Yerlestir(12f * Fizik.R, Gemi.Mod.Kilitli, 0f); kamera.Sifirla(); asama = Asama.Rapor; }
    }

    /// Ondalık ayırıcı virgül olsun: 1.33 → "1,33"
    public static string Yazi(float sayi, int basamak)
    {
        return sayi.ToString("F" + basamak, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
    }
}
