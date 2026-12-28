using System.Collections.Generic;
using UnityEngine;

/// Bütün yazılar, paneller ve harita. Oyun kuralı içermez; yalnızca
/// GorevYoneticisi'ndeki durumu gösterir ve düğmelere basılınca ona haber verir.
public class Arayuz : MonoBehaviour
{
    public GorevYoneticisi y;
    public Font yaziTipi;    // web sürümünde √ ve − gibi işaretler eksik kalmasın diye oyunla birlikte gelir

    static readonly Color Zemin = new Color(0.003f, 0.004f, 0.009f, 0.88f);
    static readonly Color Vurgu = new Color(1f, 0.72f, 0.36f);
    static readonly Color Acik = new Color(1f, 0.99f, 0.96f);
    static readonly Color Soluk = new Color(0.82f, 0.83f, 0.88f);
    static readonly Color Mavi = new Color(0.5f, 0.84f, 1f);

    // ---------- çizim malzemeleri ----------
    GUIStyle dev, baslik, metin, kucuk, sayi, orta, dugme, secenek, secili, ray, topuz;
    Texture2D daire, cember;

    // Bütün ölçüler 720 piksel yüksekliğindeki sanal bir ekrana göre yazıldı.
    // Ekrana(...) bunları gerçek ekrana çevirir, böylece her çözünürlükte aynı görünür.
    static float olcek = 1f;
    float en;   // sanal ekranın genişliği
    bool betimlemeAcik;

    static Rect Ekrana(Rect k) { return new Rect(k.x * olcek, k.y * olcek, k.width * olcek, k.height * olcek); }
    static bool Dugme(Rect k, string s, GUIStyle stil) { return GUI.Button(Ekrana(k), s, stil); }
    static float Yukseklik(string s, GUIStyle stil, float genislik)
    {
        return stil.CalcHeight(new GUIContent(s), genislik * olcek) / olcek;
    }

    // ------------------------------------------------------------ KLAVYE
    // Bütün düğmelerin klavye karşılığı var, oyun faresiz de bitirilebilir.
    readonly HashSet<KeyCode> basiliTuslar = new HashSet<KeyCode>();

    /// Tuşa yeni basıldıysa true. Basılı tutulan tuş ikinci kez sayılmaz.
    bool Tus(KeyCode k)
    {
        Event e = Event.current;
        if (e.type != EventType.KeyDown || e.keyCode != k) return false;
        bool yeni = basiliTuslar.Add(k);
        e.Use();
        return yeni;
    }

    void TusBirakmayiIzle()
    {
        if (Event.current.type == EventType.KeyUp) basiliTuslar.Remove(Event.current.keyCode);
    }

    void OnApplicationFocus(bool odakta) { basiliTuslar.Clear(); }

    /// Ekranın ana düğmesi: fareyle ya da Enter ile.
    bool AnaDugme(Rect k, string s)
    {
        bool fare = Dugme(k, s + "  (Enter)", dugme);
        return fare || GUI.enabled && (Tus(KeyCode.Return) || Tus(KeyCode.KeypadEnter));
    }

    // ------------------------------------------------------------ ANA DÖNGÜ
    void OnGUI()
    {
        if (y == null) return;
        if (dev == null || !Mathf.Approximately(olcek, Screen.height / 720f)) StilleriKur();
        en = Screen.width / olcek;
        TusBirakmayiIzle();

        switch (y.asama)
        {
            case GorevYoneticisi.Asama.Giris: GirisEkrani(); break;
            case GorevYoneticisi.Asama.Tahmin: UstSerit(); TahminPaneli(); break;
            case GorevYoneticisi.Asama.Deney: UstSerit(); UcusGostergeleri(); break;
            case GorevYoneticisi.Asama.Gerekce: UstSerit(); GerekcePaneli(); break;
            case GorevYoneticisi.Asama.Aciklama: UstSerit(); AciklamaPaneli(); break;
            case GorevYoneticisi.Asama.Rapor: RaporEkrani(); break;
        }
        if (Tus(KeyCode.M)) y.ses.AcKapat();
        if (y.asama == GorevYoneticisi.Asama.Giris || y.asama == GorevYoneticisi.Asama.Rapor) return;

        if (y.IpucuVar) IpucuPaneli();
        if (Tus(KeyCode.G)) betimlemeAcik = !betimlemeAcik;
        if (betimlemeAcik) BetimlemePaneli();

        Panel(new Rect(en - 566, 688, 526, 24));
        Yaz(new Rect(en - 560, 688, 508, 24), "B: ışık bükülmesi " + (y.BukulmeAcik ? "açık" : "kapalı")
            + "    G: görüntüyü anlat    M: ses " + (y.ses.Acik ? "açık" : "kapalı")
            + "    K: kalite " + GorevYoneticisi.KaliteAdlari[y.Kalite], kucuk, Soluk, TextAnchor.MiddleRight);
    }

    // ------------------------------------------------------------ EKRANLAR
    void GirisEkrani()
    {
        Yaz(new Rect(65, 50, 620, 80), "RELATIVITY", dev, Acik);
        Yaz(new Rect(68, 122, 390, 30), "Görelilik: bir kara delik görevi", metin, Vurgu);
        Yaz(new Rect(68, 158, 390, 90), "Bir kara deliğe yaklaşacak, ölçüm yapıp geri döneceksin. Her görevde önce tahmin et, sonra dene, en son nedenini öğren.", metin, Acik);

        Yaz(new Rect(68, 254, 390, 20), "Nasıl oynamak istersin?", kucuk, Vurgu);
        if (Dugme(new Rect(68, 278, 390, 40), "1   Destekli: ipuçları ve yol çizgisi açık", y.destekli ? secili : secenek) || Tus(KeyCode.Alpha1)) y.destekli = true;
        if (Dugme(new Rect(68, 324, 390, 40), "2   Bağımsız: ipucu ancak ilk hatadan sonra", y.destekli ? secenek : secili) || Tus(KeyCode.Alpha2)) y.destekli = false;
        if (AnaDugme(new Rect(68, 382, 200, 48), "Başla")) y.GoreveBasla(0);

        Yaz(new Rect(en - 460, 690, 420, 20), "Gemi: Sci-Fi Space Station, Helindu (CC BY 4.0)", kucuk, Soluk, TextAnchor.UpperRight);
        Panel(new Rect(56, 458, 414, 196));
        Yaz(new Rect(76, 470, 380, 20), "Tuşlar", kucuk, Vurgu);
        Yaz(new Rect(76, 494, 110, 150), "W, S\nA, D\nBoşluk\n1–4, Enter\nI\nB\nSağ fare", metin, Acik);
        Yaz(new Rect(190, 494, 270, 150), "ileri, geri\nsol, sağ (ok tuşları da olur)\nölçümü ya da deneyi başlat\nşık seç, onayla\nipucu iste\nışık bükülmesini aç, kapat\netrafa bak", metin, Soluk);
    }

    void UstSerit()
    {
        bool ucus = y.asama == GorevYoneticisi.Asama.Deney;
        Panel(new Rect(40, 16, 430, ucus ? 98 : 72));
        Yaz(new Rect(64, 24, 300, 20), "Görev " + (y.gorev + 1) + " / " + GorevYoneticisi.GorevSayisi, kucuk, Vurgu);
        Yaz(new Rect(64, 42, 390, 36), Metinler.Baslik[y.gorev], baslik, Acik);
        if (ucus) Yaz(new Rect(64, 82, 396, 24), Metinler.Hedef[y.gorev], metin, Soluk);
    }

    void TahminPaneli()
    {
        string[] secenekler = Metinler.Secenek[y.gorev];
        string cevap = secenekler == null
            ? GorevYoneticisi.Yazi(y.kaydirici, y.gorev == 0 ? 0 : y.TahminKm ? 1 : 2) + (y.TahminKm ? " km" : "R")
            : y.secim >= 0 ? secenekler[y.secim] : "";
        if (SoruPaneli("Tahminin", Metinler.Soru(y.gorev, y.gunesKutlesi), secenekler, cevap, y.gorev == 0 ? "Halkayı kur" : "Dene"))
            y.TahminiOnayla(cevap, y.TahminDogruMu());
    }

    void GerekcePaneli()
    {
        if (SoruPaneli("Gerekçen", Metinler.GerekceSorusu, Metinler.Gerekce, "", "Onayla")) y.GerekceyiOnayla();
    }

    /// Hem tahmin hem gerekçe bu paneli kullanır. Şık yoksa sayı kaydırıcısı çizer. Onaylanınca true döner.
    bool SoruPaneli(string ustYazi, string soru, string[] secenekler, string sayiYazisi, string onayYazisi)
    {
        const float x = 40f, g = 430f, ust = 92f, ic = g - 48f;
        float uyariYuk = y.mesaj.Length > 0 ? Yukseklik(y.mesaj, metin, ic) + 14f : 0f;
        float soruYuk = Yukseklik(soru, metin, ic);
        float cevapYuk = 92f;
        if (secenekler != null)
        {
            cevapYuk = 0f;
            for (int i = 0; i < secenekler.Length; i++) cevapYuk += SikYuksekligi(secenekler[i], ic) + 6f;
        }
        Panel(new Rect(x, ust, g, 46f + uyariYuk + soruYuk + 16f + cevapYuk + 66f));

        float s = ust + 18f;
        Yaz(new Rect(x + 24, s, ic, 20), ustYazi, kucuk, Vurgu);
        s += 26f;
        if (uyariYuk > 0f) Yaz(new Rect(x + 24, s, ic, uyariYuk), y.mesaj, metin, Vurgu);
        s += uyariYuk;
        Yaz(new Rect(x + 24, s, ic, soruYuk + 4f), soru, metin, Acik);
        s += soruYuk + 16f;

        if (secenekler != null)
        {
            for (int i = 0; i < secenekler.Length; i++)
            {
                float h = SikYuksekligi(secenekler[i], ic);
                if (Dugme(new Rect(x + 24, s, ic, h), (i + 1) + "   " + secenekler[i], y.secim == i ? secili : secenek)
                    || Tus(KeyCode.Alpha1 + i) || Tus(KeyCode.Keypad1 + i)) y.secim = i;
                s += h + 6f;
            }
        }
        else
        {
            Yaz(new Rect(x + 24, s, 200, 36), sayiYazisi, sayi, Vurgu);
            Yaz(new Rect(x + 184, s + 10, ic - 160, 20), "A, D ya da ok tuşları", kucuk, Soluk, TextAnchor.UpperRight);
            float eski = y.kaydirici;
            float yeni = GUI.HorizontalSlider(Ekrana(new Rect(x + 24, s + 44, ic, 22)), eski, y.KaydiriciAlt, y.KaydiriciUst, ray, topuz);
            if (yeni != eski) y.KaydiriciyiAyarla(yeni);
            s += cevapYuk;
        }

        GUI.enabled = secenekler == null || y.secim >= 0;
        bool onay = AnaDugme(new Rect(x + 24, s + 2, 210, 44), onayYazisi);
        GUI.enabled = true;
        return onay;
    }

    float SikYuksekligi(string s, float genislik) { return Mathf.Max(40f, Yukseklik("1   " + s, metin, genislik - 28f) + 14f); }

    void IpucuPaneli()
    {
        string[] hepsi = Metinler.Ipucu[y.gorev];
        int acik = y.AcikIpucu;
        bool deney = y.asama == GorevYoneticisi.Asama.Deney;
        const float g = 300f;
        float x = en - 40f - g, ust = !deney ? 92f : y.gorev == 1 ? 28f : 304f;

        string yazi = acik == 0 ? "" : hepsi[acik - 1];
        float yaziYuk = acik == 0 ? 0f : Yukseklik(yazi, metin, g - 36f) + 34f;
        bool kaldi = acik < hepsi.Length;
        Panel(new Rect(x, ust, g, 16f + yaziYuk + (kaldi ? 46f : 0f)));
        if (acik > 0)
        {
            Yaz(new Rect(x + 18, ust + 10, g - 36, 20), "İpucu " + acik + " / " + hepsi.Length, kucuk, Mavi);
            Yaz(new Rect(x + 18, ust + 32, g - 36, yaziYuk), yazi, metin, Acik);
        }
        if (kaldi && (Dugme(new Rect(x + 8, ust + 8 + yaziYuk, g - 16, 40), acik == 0 ? "İpucu iste  (I)" : "Sonraki ipucu  (I)", secenek) || Tus(KeyCode.I)))
            y.IpucuIste();
    }

    void BetimlemePaneli()
    {
        float x = 486f, g = en - 340f - 16f - x;
        string s = Metinler.Betimleme[y.gorev];
        float h = Yukseklik(s, metin, g - 36f);
        Panel(new Rect(x, 16, g, h + 48));
        Yaz(new Rect(x + 18, 26, g - 36, 20), "Ekranda ne var?", kucuk, Mavi);
        Yaz(new Rect(x + 18, 48, g - 36, h + 4), s, metin, Acik);
    }

    void UcusGostergeleri()
    {
        float r = y.gemi.Uzaklik / Fizik.R;
        bool saatGorevi = y.gorev == 2 || y.gorev == 4;

        // Sol alt: gemi verileri
        if (y.gorev > 0)
        {
            Panel(new Rect(40, 548, 264, 132));
            Yaz(new Rect(60, 560, 220, 20), "Kara deliğe uzaklık", kucuk, Soluk);
            Yaz(new Rect(60, 578, 220, 40), y.TahminKm ? GorevYoneticisi.Yazi(r * Fizik.UfukKm(y.gunesKutlesi), 1) + " km" : GorevYoneticisi.Yazi(r, 2) + "R", sayi, Acik);
            string alt = "Gemi askıda,\nmotor çekimi dengeliyor.";
            if (y.gorev == 1) alt = "Hızın: yörünge hızının " + GorevYoneticisi.Yazi(y.gemi.hiz.magnitude / Fizik.DaireselHiz(r * Fizik.R), 2) + " katı"
                                  + "\nİtici: " + (y.gemi.iticiKilitli ? "kilitli" : y.gemi.IticiAcik ? "açık" : "kapalı");
            if (saatGorevi) alt = "Askıda kalmak için gereken itki:\nbaşlangıçtakinin " + GorevYoneticisi.Yazi(Fizik.Cekim(r * Fizik.R) / Fizik.Cekim(5f * Fizik.R), 1) + " katı";
            Yaz(new Rect(60, 624, 236, 48), alt, kucuk, Soluk);
        }

        // Sağ üst: saatler
        if (saatGorevi) Saatler("Gemi", y.gemiSaati / y.saatinSuresi, "İstasyon", y.istasyonSaati / y.saatinSuresi, y.HedefSaat * 1.25f, " saat");
        if (y.gorev == 3)
        {
            Saatler("Sonda", y.gemiSaati, "İstasyon", y.istasyonSaati, 24f, " s");
            if (y.sonda.Dusuyor) SondaPaneli();
        }
        if (y.gorev == 0) SinyalPaneli();

        // Sağ alt: harita
        if (y.gorev == 1)
        {
            Harita(new Rect(en - 280, 440, 240, 240), false);
            if (y.altAdim == 1)
            {
                Panel(new Rect(en - 280, 390, 240, 46));
                float tur = Mathf.Clamp01(y.gemi.MotorsuzAci / 360f);
                Yaz(new Rect(en - 266, 396, 212, 20), "Motorsuz tur: %" + GorevYoneticisi.Yazi(tur * 100f, 0), kucuk, Acik);
                Cubuk(new Rect(en - 266, 419, 212, 8), tur, Vurgu);
            }
        }

        // Alt orta: mesaj, altında tuşlar ya da çalan sesin altyazısı
        string tus = "";
        if (y.gorev == 1 && y.altAdim == 1) tus = "W: hızlan    S: yavaşla    A: içeri    D: dışarı";
        if (saatGorevi) tus = y.olcumVar ? Metinler.SaatSesi : "W: yaklaş    S: uzaklaş    Boşluk: ölçümü başlat";
        if (y.gorev == 3) tus = y.sonda.Dusuyor ? Metinler.SondaSesi : "Boşluk: sondayı bırak";
        if (y.mesaj.Length > 0)
        {
            Rect k = new Rect(320, 578, en - 616, 102);
            Panel(k);
            Yaz(new Rect(k.x + 16, k.y + 6, k.width - 32, tus.Length > 0 ? 64 : 90), y.mesaj, orta, Acik);
            if (tus.Length > 0) Yaz(new Rect(k.x + 10, k.y + 74, k.width - 20, 20), tus, kucuk, Vurgu, TextAnchor.MiddleCenter);
        }
    }

    void AciklamaPaneli()
    {
        const float x = 40f, g = 430f, ic = g - 48f;
        GorevYoneticisi.Kayit kayit = y.kayitlar[y.gorev];
        string sonuc = (kayit.ilkTahminDogru ? "İlk tahminin doğruydu: " : "İlk tahminin: ") + kayit.tahmin;
        if (kayit.ilkSecim >= 0 && Metinler.SecimYorumu[y.gorev][kayit.ilkSecim].Length > 0)
            sonuc += "\n" + Metinler.SecimYorumu[y.gorev][kayit.ilkSecim];

        float sonucYuk = Yukseklik(sonuc, metin, ic);
        float metinYuk = Yukseklik(Metinler.Aciklama[y.gorev], metin, ic);
        Panel(new Rect(x, 92, g, 122f + sonucYuk + metinYuk));
        Yaz(new Rect(x + 24, 108, ic, 20), y.ses.AnlatimVar(y.gorev) ? "Ne oldu?  (sesli anlatımın dökümü)" : "Ne oldu?", kucuk, Vurgu);
        Yaz(new Rect(x + 24, 132, ic, sonucYuk + 4f), sonuc, metin, kayit.ilkTahminDogru ? Mavi : Vurgu);
        Yaz(new Rect(x + 24, 144 + sonucYuk, ic, metinYuk + 4f), Metinler.Aciklama[y.gorev], metin, Acik);

        // Sağda: açıklamayı oyuncunun kendi verisiyle gösteren görsel
        Rect k = new Rect(en - 380, 92, 340, 300);
        if (y.gorev == 1) Harita(k, true);
        if (y.gorev == 2 || y.gorev == 4) ZamanGrafigi(k);
        if (y.gorev == 3) SondaGrafigi(k);

        if (AnaDugme(new Rect(x + 24, 156 + sonucYuk + metinYuk, 230, 44), y.gorev < GorevYoneticisi.GorevSayisi - 1 ? "Sonraki görev" : "Raporu gör")) y.Devam();
    }

    void RaporEkrani()
    {
        float x = en / 2f - 450f;
        Panel(new Rect(x, 50, 900, 620));
        int dogru = 0;
        for (int i = 0; i < y.kayitlar.Length; i++) if (y.kayitlar[i].ilkTahminDogru) dogru++;
        Yaz(new Rect(x + 36, 70, 600, 44), "Görev raporu", baslik, Acik);
        Yaz(new Rect(x + 564, 78, 300, 24), y.destekli ? "Destekli oynadın" : "Bağımsız oynadın", metin, Soluk, TextAnchor.UpperRight);
        Yaz(new Rect(x + 36, 112, 828, 48), "Beş tahminden " + dogru + " tanesi ilk seferde doğruydu. Son görevde ölçümü " + y.kayitlar[4].deneme
            + ", gerekçeyi " + y.gerekceDeneme + " denemede, ipucu almadan tamamladın.", metin, Acik);

        string[] gozlem =
        {
            "Ufuk: " + GorevYoneticisi.Yazi(y.IlkUfukKm, 0) + " km",
            "En küçük kararlı yörünge: 3R",
            "Saatler 2 kat ayrılıyor: 1,33R",
            "Ufku geçtiği hiç görülmez",
            "Saatler 3 kat ayrılıyor: 27 km"
        };
        float[] sutun = { x + 36, x + 196, x + 442, x + 716, x + 800 };
        string[] ad = { "Görev", "İlk tahminin", "Gözlem", "Deneme", "İpucu" };
        for (int i = 0; i < 5; i++) Yaz(new Rect(sutun[i], 176, 160, 20), ad[i], kucuk, Vurgu);
        for (int i = 0; i < y.kayitlar.Length; i++)
        {
            float s = 204f + i * 72f;
            Kutu(new Rect(x + 36, s - 4, 828, 1), new Color(1f, 1f, 1f, 0.12f));
            Yaz(new Rect(sutun[0], s + 6, 152, 48), Metinler.Baslik[i], metin, Acik);
            Yaz(new Rect(sutun[1], s + 6, 232, 60), (y.kayitlar[i].ilkTahminDogru ? "Doğru: " : "") + y.kayitlar[i].tahmin, metin, y.kayitlar[i].ilkTahminDogru ? Mavi : Vurgu);
            Yaz(new Rect(sutun[2], s + 6, 262, 48), gozlem[i], metin, Acik);
            Yaz(new Rect(sutun[3], s + 6, 70, 48), y.kayitlar[i].deneme.ToString(), metin, Acik);
            Yaz(new Rect(sutun[4], s + 6, 70, 48), i == 4 ? "yok" : y.kayitlar[i].ipucu.ToString(), metin, Acik);
        }
        if (AnaDugme(new Rect(x + 36, 594, 230, 48), "Baştan oyna")) y.BastanBasla();
    }

    // ------------------------------------------------------------ GRAFİKLER
    /// Gemi saatinin hızı uzaklığa göre: √(1 − R/r). Mavi noktalar oyuncunun ölçümleri.
    void ZamanGrafigi(Rect k)
    {
        Rect a = GrafikZemini(k, "Gemi saati, istasyona göre ne kadar hızlı?", "uzaklık (R)", 1f, 5f, 0f, 1f);
        for (int i = 0; i <= 90; i++)
        {
            float u = 1f + 4f * i / 90f * (i / 90f);   // ufka yakın daha sık nokta
            GrafikNoktasi(a, u, Fizik.ZamanOrani(u * Fizik.R), 1f, 5f, 0f, 1f, Vurgu, 3f);
        }
        float hedef = 1f / y.HedefSaat;
        Kutu(new Rect(a.x, a.yMax - a.height * hedef, a.width, 1), new Color(1f, 1f, 1f, 0.35f));
        Yaz(new Rect(a.x + 70, a.yMax - a.height * hedef + 3, a.width - 70, 20), "hedef: 1/" + GorevYoneticisi.Yazi(y.HedefSaat, 0), kucuk, Soluk, TextAnchor.UpperRight);
        for (int i = 0; i < y.olcumler.Count; i++) GrafikNoktasi(a, y.olcumler[i].x, y.olcumler[i].y, 1f, 5f, 0f, 1f, Mavi, 11f);
        Yaz(new Rect(k.x + 18, k.yMax - 28, k.width - 36, 20), "Mavi nokta: senin ölçümün", kucuk, Mavi);
    }

    /// Sondanın uzaklığı, iki ayrı saate göre.
    void SondaGrafigi(Rect k)
    {
        const float enUzun = 20f;
        Rect a = GrafikZemini(k, "Sondanın uzaklığı (R)", "geçen süre (s)", 0f, enUzun, 1f, 5f);
        for (int i = 0; i < y.sondaIstasyon.Count; i++) GrafikNoktasi(a, y.sondaIstasyon[i].x, y.sondaIstasyon[i].y, 0f, enUzun, 1f, 5f, Mavi, 3f);
        for (int i = 0; i < y.sondaKendi.Count; i++) GrafikNoktasi(a, y.sondaKendi[i].x, y.sondaKendi[i].y, 0f, enUzun, 1f, 5f, Vurgu, 3f);
        Yaz(new Rect(k.x + 18, k.yMax - 28, k.width - 36, 20), "<color=#80D6FF>istasyon saatine göre</color>    <color=#FFB85C>sondanın saatine göre</color>", kucuk, Acik);
    }

    Rect GrafikZemini(Rect k, string dikey, string yatay, float x0, float x1, float y0, float y1)
    {
        Panel(k);
        Yaz(new Rect(k.x + 18, k.y + 12, k.width - 36, 20), dikey, kucuk, Acik);
        Rect a = new Rect(k.x + 44, k.y + 42, k.width - 66, k.height - 114);
        Kutu(new Rect(a.x, a.y, 1, a.height), Soluk);
        Kutu(new Rect(a.x, a.yMax, a.width, 1), Soluk);
        Yaz(new Rect(k.x + 8, a.y - 8, 28, 20), GorevYoneticisi.Yazi(y1, 0), kucuk, Soluk, TextAnchor.UpperRight);
        Yaz(new Rect(k.x + 8, a.yMax - 12, 28, 20), GorevYoneticisi.Yazi(y0, 0), kucuk, Soluk, TextAnchor.UpperRight);
        Yaz(new Rect(a.x - 4, a.yMax + 5, 40, 20), GorevYoneticisi.Yazi(x0, 0), kucuk, Soluk);
        Yaz(new Rect(a.xMax - 40, a.yMax + 5, 44, 20), GorevYoneticisi.Yazi(x1, 0), kucuk, Soluk, TextAnchor.UpperRight);
        Yaz(new Rect(a.x + 40, a.yMax + 5, a.width - 80, 20), yatay, kucuk, Soluk, TextAnchor.UpperCenter);
        return a;
    }

    void GrafikNoktasi(Rect a, float px, float py, float x0, float x1, float y0, float y1, Color renk, float boy)
    {
        float sx = a.x + (px - x0) / (x1 - x0) * a.width, sy = a.yMax - (py - y0) / (y1 - y0) * a.height;
        if (sx < a.x - 1 || sx > a.xMax + 1 || sy < a.y - 1 || sy > a.yMax + 1) return;
        GUI.color = renk;
        GUI.DrawTexture(Ekrana(new Rect(sx - boy / 2f, sy - boy / 2f, boy, boy)), boy > 4f ? daire : Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    // ------------------------------------------------------------ PARÇALAR
    void SinyalPaneli()
    {
        float x = en - 320f;
        Panel(new Rect(x, 28, 280, 104));
        SinyalSatiri(x + 20, 44, "Dıştaki sinyal", y.sinyalDisR, Mavi);
        SinyalSatiri(x + 20, 84, "İçteki sinyal", y.sinyalIcR, new Color(1f, 0.5f, 0.45f));
    }

    void SinyalSatiri(float x, float s, string ad, float r, Color renk)
    {
        string durum = r >= 9f * Fizik.R ? "gemiye ulaştı" : r < 0.6f * Fizik.R ? "geri dönmedi" : "yolda";
        Yaz(new Rect(x, s, 140, 28), ad, metin, renk);
        Yaz(new Rect(x + 120, s, 120, 28), durum, metin, Acik, TextAnchor.UpperRight);
    }

    void Saatler(string ad1, float d1, string ad2, float d2, float enCok, string birim)
    {
        float x = en - 320f;
        Panel(new Rect(x, 28, 280, 136));
        Yaz(new Rect(x + 20, 40, 120, 30), ad1, metin, Vurgu);
        Yaz(new Rect(x + 120, 40, 140, 30), GorevYoneticisi.Yazi(d1, 2) + birim, metin, Acik, TextAnchor.UpperRight);
        Cubuk(new Rect(x + 20, 72, 240, 8), d1 / enCok, Vurgu);
        Yaz(new Rect(x + 20, 98, 120, 30), ad2, metin, Mavi);
        Yaz(new Rect(x + 120, 98, 140, 30), GorevYoneticisi.Yazi(d2, 2) + birim, metin, Acik, TextAnchor.UpperRight);
        Cubuk(new Rect(x + 20, 130, 240, 8), d2 / enCok, Mavi);
    }

    void SondaPaneli()
    {
        float x = en - 320f;
        Panel(new Rect(x, 176, 280, 112));
        Yaz(new Rect(x + 20, 188, 120, 26), "Uzaklığı", metin, Soluk);
        Yaz(new Rect(x + 120, 188, 140, 26), GorevYoneticisi.Yazi(y.sonda.Uzaklik / Fizik.R, 4) + "R", metin, Acik, TextAnchor.UpperRight);
        Yaz(new Rect(x + 20, 216, 130, 26), "Işık frekansı", metin, Soluk);
        Yaz(new Rect(x + 120, 216, 140, 26), "%" + GorevYoneticisi.Yazi(y.sonda.RenkOrani * 100f, 1), metin, Acik, TextAnchor.UpperRight);
        Kutu(new Rect(x + 20, 252, 240, 16), new Color(1f, 1f, 1f, 0.25f));
        Kutu(new Rect(x + 21, 253, 238, 14), Sonda.IsikRengi(y.sonda.RenkOrani));
    }

    /// Yörüngeye tepeden bakış: ufuk, geminin izi ve motorsuz gidilecek yol.
    void Harita(Rect k, bool aciklama)
    {
        Panel(k);
        float menzil = Mathf.Clamp(y.gemi.Uzaklik * 1.5f, 5f * Fizik.R, 17f * Fizik.R);   // kenara kadar uzaklık
        float hOlcek = k.width / 2f / menzil;

        Daire(k, Fizik.R * hOlcek, daire, Color.black);
        Daire(k, Fizik.R * hOlcek, cember, Vurgu);
        if (aciklama) Daire(k, Fizik.KararliSinir * hOlcek, cember, Mavi);
        else if (y.YolGorunur) Noktalar(k, y.tahminiYorunge, hOlcek, new Color(0.5f, 0.84f, 1f, 0.55f), 2f, 2);
        Noktalar(k, y.iz, hOlcek, new Color(1f, 0.72f, 0.36f, 0.8f), 2f, 1);
        Nokta(k, y.gemi.transform.position, hOlcek, Acik, 7f);
        Yaz(new Rect(k.x + 10, k.y + 6, 220, 20), aciklama ? "<color=#80D6FF>3R sınırı</color>   <color=#FFB85C>ufuk ve izin</color>"
            : (y.YolGorunur ? "<color=#80D6FF>motorsuz yolun</color>   " : "") + "<color=#FFB85C>izin</color>", kucuk, Acik);
    }

    void Daire(Rect k, float yaricap, Texture2D doku, Color renk)
    {
        GUI.color = renk;
        GUI.DrawTexture(Ekrana(new Rect(k.center.x - yaricap, k.center.y - yaricap, 2f * yaricap, 2f * yaricap)), doku);
        GUI.color = Color.white;
    }

    void Noktalar(Rect k, List<Vector3> liste, float hOlcek, Color renk, float boy, int atla)
    {
        for (int i = 0; i < liste.Count; i += atla) Nokta(k, liste[i], hOlcek, renk, boy);
    }

    void Nokta(Rect k, Vector3 p, float hOlcek, Color renk, float boy)
    {
        float px = k.center.x + p.x * hOlcek, py = k.center.y - p.z * hOlcek;
        if (px < k.x + 3 || px > k.xMax - 3 || py < k.y + 3 || py > k.yMax - 3) return;
        GUI.color = renk;
        GUI.DrawTexture(Ekrana(new Rect(px - boy / 2f, py - boy / 2f, boy, boy)), boy > 4f ? daire : Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Panel(Rect k) { Kutu(k, Zemin); }

    void Cubuk(Rect k, float oran, Color renk)
    {
        Kutu(k, new Color(1f, 1f, 1f, 0.14f));
        Kutu(new Rect(k.x, k.y, k.width * Mathf.Clamp01(oran), k.height), renk);
    }

    static void Kutu(Rect k, Color renk)
    {
        GUI.color = renk;
        GUI.DrawTexture(Ekrana(k), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    static void Yaz(Rect k, string s, GUIStyle stil, Color renk) { Yaz(k, s, stil, renk, stil.alignment); }

    static void Yaz(Rect k, string s, GUIStyle stil, Color renk, TextAnchor hiza)
    {
        TextAnchor eski = stil.alignment;
        stil.alignment = hiza;
        stil.normal.textColor = renk;
        GUI.Label(Ekrana(k), s, stil);
        stil.alignment = eski;
    }

    // ------------------------------------------------------------ STİLLER
    void StilleriKur()
    {
        olcek = Screen.height / 720f;
        metin = Stil(17, FontStyle.Normal, TextAnchor.UpperLeft);
        kucuk = Stil(14, FontStyle.Normal, TextAnchor.UpperLeft);
        orta = Stil(17, FontStyle.Normal, TextAnchor.MiddleCenter);
        baslik = Stil(28, FontStyle.Bold, TextAnchor.UpperLeft);
        sayi = Stil(30, FontStyle.Bold, TextAnchor.UpperLeft);
        dev = Stil(64, FontStyle.Bold, TextAnchor.UpperLeft);

        Color koyu = new Color(0.08f, 0.05f, 0.02f);
        dugme = DugmeStili(Vurgu, new Color(1f, 0.82f, 0.55f), koyu, TextAnchor.MiddleCenter);
        dugme.fontStyle = FontStyle.Bold;
        secenek = DugmeStili(new Color(1f, 1f, 1f, 0.08f), new Color(1f, 1f, 1f, 0.18f), Acik, TextAnchor.MiddleLeft);
        secili = DugmeStili(Mavi, Mavi, new Color(0.02f, 0.06f, 0.1f), TextAnchor.MiddleLeft);

        if (daire == null) daire = DaireDokusu(false);
        if (cember == null) cember = DaireDokusu(true);

        ray = new GUIStyle();
        ray.normal.background = DuzDoku(new Color(1f, 1f, 1f, 0.2f));
        ray.fixedHeight = 22f * olcek;
        topuz = new GUIStyle();
        topuz.normal.background = DuzDoku(Vurgu);
        topuz.fixedWidth = 14f * olcek;
        topuz.fixedHeight = 22f * olcek;
    }

    GUIStyle Stil(int boy, FontStyle tur, TextAnchor hiza)
    {
        GUIStyle s = new GUIStyle();
        s.font = yaziTipi;
        s.fontSize = Mathf.RoundToInt(boy * olcek);
        s.fontStyle = tur;
        s.alignment = hiza;
        s.wordWrap = true;
        s.richText = true;
        return s;
    }

    GUIStyle DugmeStili(Color zemin, Color uzerinde, Color yazi, TextAnchor hiza)
    {
        GUIStyle s = Stil(17, FontStyle.Normal, hiza);
        int bosluk = Mathf.RoundToInt(14f * olcek);
        s.padding = new RectOffset(bosluk, bosluk, 0, 0);
        s.normal.background = DuzDoku(zemin);
        s.hover.background = DuzDoku(uzerinde);
        s.active.background = DuzDoku(uzerinde);
        s.normal.textColor = s.hover.textColor = s.active.textColor = yazi;
        return s;
    }

    static Texture2D DuzDoku(Color c)
    {
        Texture2D t = new Texture2D(1, 1);
        t.SetPixel(0, 0, c);
        t.Apply();
        t.hideFlags = HideFlags.HideAndDontSave;
        return t;
    }

    static Texture2D DaireDokusu(bool bos)
    {
        const int n = 128;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                float d = new Vector2(i - n / 2f + 0.5f, j - n / 2f + 0.5f).magnitude;
                float a = Mathf.Clamp01(n / 2f - d);
                if (bos) a *= Mathf.Clamp01(d - (n / 2f - 6f));
                t.SetPixel(i, j, new Color(1f, 1f, 1f, a));
            }
        t.Apply();
        t.hideFlags = HideFlags.HideAndDontSave;
        return t;
    }
}
