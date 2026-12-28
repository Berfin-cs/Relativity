using UnityEngine;

/// Oyundaki bütün öğretim metinleri. Bir cümleyi değiştirmek için yalnızca bu dosyaya bak.
/// Dizilerin sırası görev sırasıdır: 0 Sınırı bul, 1 Yörüngede kal, 2 Zamanı bük, 3 Son sinyal, 4 Kendi başına.
public static class Metinler
{
    public static readonly string[] Baslik = { "Sınırı bul", "Yörüngede kal", "Zamanı bük", "Son sinyal", "Kendi başına" };

    public static readonly string[] Hedef =
    {
        "Uyarı halkasını tam olay ufkuna kur.",
        "Motor kapalıyken bir tam tur at.",
        "Gemide 1, istasyonda 2 saat geçsin.",
        "Sondayı bırak, istasyondan görüneni izle.",
        "Gemide 1, istasyonda 3 saat geçsin."
    };

    public static string Soru(int gorev, float kutle)
    {
        string m = GorevYoneticisi.Yazi(kutle, 0);
        switch (gorev)
        {
            case 0: return "Bu kara deliğin kütlesi <b>" + m + " Güneş</b>.\n\nOlay ufkunun yarıçapı, her Güneş kütlesi için yaklaşık 3 km'dir. Halkayı kaç km'ye kurmalısın?";
            case 1: return "Motorunu kapatırsan kara deliğe en fazla ne kadar yaklaşıp yine de kararlı dönebilirsin? (R = ufkun yarıçapı)";
            case 2: return "Uzaydaki saatler her yerde aynı hızda akmaz:\n\n<b>gemi süresi = istasyon süresi × √(1 − R/r)</b>\n\nGemide 1 saat, istasyonda 2 saat geçmesi için kaç R uzaklıkta beklemelisin?";
            case 3: return "Ufka doğru bir sonda bırakıyorsun. Uzaktaki istasyondan bakan biri sondanın ufku geçtiğini ne zaman görür?";
            default: return "Yeni bir kara delik. Kütlesi <b>" + m + " Güneş</b>.\n\nBu kez gemide 1 saat geçerken istasyonda <b>3 saat</b> geçmeli. Kaç km uzakta beklemelisin?\n\nBaşarı ölçütü: ölçümde 3 saat (en çok 0,2 sapma) ve doğru gerekçe. Bu görevde ipucu yok.";
        }
    }

    public static readonly string[][] Secenek =
    {
        null,
        new[] { "Hiçbir yerde. Kara delik her şeyi yutar.", "Ufkun hemen dışında, 1R", "1,5R", "3R" },
        null,
        new[] { "Birkaç saniye içinde", "Hiçbir zaman", "Sonda ışık hızına ulaştığında", "Sondanın yakıtı bittiğinde" },
        null
    };

    // ---------- İPUÇLARI: basamak basamak, sonuncusu işlemi neredeyse tamamlar ----------
    public static readonly string[][] Ipucu =
    {
        new[]
        {
            "Kütle iki katına çıkarsa ufkun yarıçapı da iki katına çıkar. Kütleyle doğru orantılı.",
            "Örnek: 4 Güneş kütlesi için ufuk 4 × 3 = 12 km olur.",
            "Kütle sayısını 3 km ile çarp. Bulduğun sayı yarıçaptır, halka tam oraya gelecek."
        },
        new[]
        {
            "Parlak diske bak. Gaz da motorsuz döner. İç kenarından daha içeride neden gaz yok?",
            "Diskin iç kenarı, ufuk yarıçapının üç katında.",
            "Uçarken W tuşuna kısa kısa bas. Haritadaki mavi çizgi kapalı bir halka olunca bırak."
        },
        new[]
        {
            "Önce oranı yaz: gemi süresi / istasyon süresi = 1/2.",
            "√(1 − R/r) = 1/2. Karekökten kurtulmak için iki tarafın karesini al: 1 − R/r = 1/4.",
            "Demek ki R/r = 3/4. Buradan r'yi R cinsinden bul."
        },
        new[]
        {
            "Zamanı bük görevini hatırla. Ufka yaklaştıkça gemi saati istasyona göre nasıl akıyordu?",
            "r, R'ye yaklaşınca √(1 − R/r) sıfıra yaklaşır.",
            "Oran sıfıra giderse istasyon, sondanın son saniyesini ne kadar bekler?"
        },
        new string[0]
    };

    // ---------- YANILGIYA ÖZEL GERİ BİLDİRİM ----------
    public static string UfukYanilgisi(float km, float kutle)
    {
        float ufuk = Fizik.UfukKm(kutle);
        if (Mathf.Abs(km - 2f * ufuk) <= 0.05f * ufuk) return " Çapı kullanmış olabilirsin. 3 km yarıçaptır, ikiyle çarpma.";
        if (Mathf.Abs(km - kutle) <= 0.5f) return " Kütleyi doğrudan km saymış olabilirsin. Her Güneş kütlesi 3 km eder.";
        return "";
    }

    /// Ölçülen yer, sık yapılan bir hesap hatasına denk geliyorsa o hatayı adıyla söyler.
    public static string ZamanYanilgisi(float rBoluR, float hedefOran)
    {
        float karesiz = 1f / (1f - 1f / hedefOran);   // karekök unutulursa çıkan uzaklık
        if (Yakin(rBoluR, hedefOran) && Yakin(rBoluR, karesiz))
            return "2R'de 1 − R/r = 1/2 olur, ama saat oranı bunun karekökü: 0,71. İçeride 1/2 değil 1/4 kalmalı.";
        if (Yakin(rBoluR, hedefOran))
            return "Uzaklıkla zaman doğru orantılı değil. " + GorevYoneticisi.Yazi(hedefOran, 0) + " kat fark için " + GorevYoneticisi.Yazi(hedefOran, 0) + "R'ye gitmek yetmez.";
        if (Yakin(rBoluR, karesiz)) return "Karekökü unutmuş olabilirsin. Önce oranın karesini al, sonra r'yi bul.";
        if (hedefOran > 2.5f && Yakin(rBoluR, 4f / 3f)) return "Burası önceki görevin cevabı, 2 katlık fark veriyor. Şimdi 3 kat gerekiyor.";
        return "";
    }
    static bool Yakin(float a, float b) { return Mathf.Abs(a - b) <= 0.05f * b; }

    /// Çoktan seçmeli tahminin nesi yanlıştı?
    public static readonly string[][] SecimYorumu =
    {
        null,
        new[]
        {
            "Kara delik uzaktaki bir cismi, aynı kütledeki bir yıldızdan fazla çekmez. 5R civarında motorsuz döndün ve yutulmadın.",
            "1R ufkun kendisi. Orada hiçbir şey dönemez.",
            "1,5R'de yalnızca ışık dönebilir, o da kararsız bir yörüngede.",
            ""
        },
        null,
        new[]
        {
            "Bunu sondanın kendi saati söyler. İstasyonun saatinde o an hiç gelmez.",
            "",
            "İstasyondan bakınca sonda hızlanıp geçmiyor, tam tersine yavaşlıyor.",
            "Düşmek için yakıt gerekmez. Sonda zaten motorsuz düşüyordu."
        },
        null
    };

    // ---------- SON GÖREVİN GEREKÇESİ ----------
    public const string GerekceSorusu = "Ölçüm tuttu. Şimdi gerekçeni seç: neden tam bu uzaklık?";
    public const int DogruGerekce = 1;
    public static readonly string[] Gerekce =
    {
        "Uzaklık 3 kat azaldığı için zaman da 3 kat yavaşladı.",
        "√(1 − R/r) = 1/3 olması için r = 9R/8 olmalı.",
        "Gemi burada daha hızlı gittiği için saati yavaşladı.",
        "Güçlü çekim saatin çarklarını yavaşlattı."
    };
    public static readonly string[] GerekceYorumu =
    {
        "Zaman uzaklıkla doğru orantılı değil. 2 katlık fark 1,33R'deydi, 3 katlık fark ona çok yakın bir yerde çıktı.",
        "",
        "Ölçüm sırasında gemi duruyordu. Fark hızdan değil, kara deliğe yakınlıktan geldi.",
        "Bozulan saat değil. Orada her şey, kalbin bile, istasyona göre aynı oranda yavaş akar."
    };

    // ---------- AÇIKLAMALAR (sesli anlatım eklenirse dökümü de budur) ----------
    public static readonly string[] Aciklama =
    {
        "Dıştaki sinyal döndü, içteki dönmedi. İkisinin arasındaki sınır <b>olay ufku</b>: R = 2GM/c².\n\nSiyah bölge halkandan büyük görünüyor. O bölge ufkun kendisi değil, <b>gölgesi</b>. Kara delik yakınından geçen ışığı da yakaladığı için gölge, uzaktan ufkun yaklaşık 2,6 katı görünür.\n\nB tuşuyla ışığın bükülmesini kapatıp farkı görebilirsin.",
        "3R'nin dışında hızın uygunsa sonsuza dek dönersin. <b>Kara delik her şeyi yutmaz.</b>\n\n1,5R ile 3R arasında dairesel yörünge var ama kararlı değil. Küçücük bir hata büyür ve düşersin.\n\nParlak diskin iç kenarı da 3R'de. Gaz daha içeride tutunamıyor.",
        "√(1 − R/r) = 1/2 ise R/r = 3/4, yani <b>r = 4R/3 ≈ 1,33R</b>.\n\nGemideki saat sana göre hep normal akar. Fark ancak iki saati karşılaştırınca ortaya çıkar.\n\nOrada beklemek için motorun sürekli çalışması gerekti, çünkü burası 3R'nin çok içinde. Gökyüzünün de yarıdan fazlasını gölge kapladı.",
        "İstasyondan bakan biri sondanın ufku geçtiğini <b>hiç görmez</b>. Sonda yavaşlar, ışığı kızarır ve söner.\n\nSondanın kendi saatine göre ise ufka varış sonlu sürer. Sonda ufku geçer gider.\n\nİki anlatım da doğru. Genel görelilikte “şu anda ne oluyor” sorusunun cevabı, kimin saatine baktığına bağlıdır.",
        "√(1 − R/r) = 1/3 ise R/r = 8/9, yani r = 9R/8. Ufuk 8 × 3 = 24 km olduğu için <b>r = 27 km</b>.\n\n2 kattan 3 kata çıkmak için ufka yalnızca birkaç km daha yaklaştın. Grafikte eğri ufka yakın dikleşiyor: orada küçük bir adım, zamanı çok değiştirir."
    };

    // ---------- ERİŞİLEBİLİRLİK ----------
    /// Ekrandaki görüntünün yazılı karşılığı (G tuşu)
    public static readonly string[] Betimleme =
    {
        "Ortada siyah bir daire: kara deliğin gölgesi. Çevresinde turuncu bir gaz diski var. Diskin arkadaki kısmı ışık büküldüğü için gölgenin üstünden kemer gibi görünüyor. Turuncu çember senin halkan, mavi çember dışarı giden sinyal.",
        "Gemi, kara deliğin çevresinde yandan görünüyor. Haritada ortadaki turuncu çember ufuk, beyaz nokta gemi. Turuncu iz geçtiğin yol, mavi noktalar motorsuz gideceğin yol.",
        "Ufka yaklaştıkça siyah gölge büyüyor ve gökyüzünün yarısından fazlasını kaplıyor. Turuncu çember tahmin ettiğin uzaklık.",
        "Geminin ilerisinde küçük bir ışık noktası var: sonda. Rengi mavi beyazdan sarıya, kırmızıya ve siyaha dönüyor. Hareketi giderek yavaşlıyor.",
        "Görünüm Zamanı bük görevine benziyor. Turuncu çember tahmin ettiğin uzaklık. Hedef yer ufka öncekinden daha yakın."
    };

    /// Oynayan sesin yazılı karşılığı
    public const string SaatSesi = "Ses: tiz tık istasyon saati, kalın tık gemi saati. Hangisi daha sık?";
    public const string SondaSesi = "Ses: sondanın bipleri seyrekleşiyor ve kalınlaşıyor.";
}
