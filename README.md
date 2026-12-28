# Relativity

Bir kara deliğin çevresinde uzaklık seçip sonucunu deneyerek öğrendiğin, tarayıcıda oynanan 3D bir eğitsel oyun.

**[Oyunu oyna](https://berfin-cs.github.io/Relativity/)**

![Relativity oyunundan bir ekran](docs/ekran.png)

## Kazanım ve hedef oyuncu

- **Hedef oyuncu:** Üniversite lisans öğrencileri. Kareköklü denklem çözebilmek yeterli, görelilik bilgisi gerekmez.
- **Kazanım:** Oyuncu, bir kara deliğin çevresinde istenen saat farkı için gereken uzaklığı hesaplar ve gerekçesini seçer.

## Nasıl oynanır?

Her görevde önce tahmin et, sonra dene, en son nedenini oku. Beş görev var. Son görevde ipucu yok.

| Tuş | Ne yapar? |
| --- | --- |
| W, S ya da yukarı, aşağı ok | Yaklaş ve uzaklaş, yörüngede hızlan ve yavaşla |
| A, D ya da sol, sağ ok | Sayıyı ayarla, yörüngede içeri ve dışarı it |
| Boşluk | Ölçümü ya da deneyi başlat |
| 1–4 ve Enter | Şık seç, onayla |
| I | İpucu iste |
| B | Işığın bükülmesini aç, kapat |
| G | Ekrandaki görüntünün yazılı anlatımı |
| M | Sesi aç, kapat |
| K | Görüntü kalitesi |
| Sağ fare tuşu, tekerlek | Etrafa bak, yaklaştır |

Oyun yalnızca klavyeyle bitirilebilir ve ses kapalıyken de anlaşılır.

## Projeyi açmak

1. Depoyu indir ve klasörü Unity Hub'dan aç.
2. `Assets/Ufuk/Ufuk.unity` sahnesini aç ve Play'e bas.
3. Web sürümü için üst menüden **Ufuk > Web Sürümü Al (docs)**.

- **Unity sürümü:** 6000.6.4f1 (Unity 6.6, URP)
- **Test edilen tarayıcı ve cihazlar:** (en az iki tarayıcı yaz)

## Fizik modeli ve sınırları

- Işığın yolu ve saatlerin hızı Schwarzschild çözümünden hesaplanır.
- Geminin yörüngesi basitleştirilmiş Paczyński–Wiita modeliyle hesaplanır.
- Saat hesabı gemi dururken yapılır, hızın etkisi katılmaz.
- Kara delik dönmüyor kabul edilir. Gelgit kuvveti yok sayılır.

## Kaynak ve lisans

| Varlık | Kaynak | Lisans |
| --- | --- | --- |
| Kod ve shader | Claude yardımıyla bu proje için yazıldı | © 2026 Berfin Erdem. Tüm hakları saklıdır, izinsiz kullanılamaz. |
| Sesler | Kodla üretiliyor, ses dosyası yok | Projeyle aynı |
| Gemi modeli | ["Sci-Fi Space Station", Helindu](https://sketchfab.com/3d-models/sci-fi-space-station-f6b9106fffc64fec93cabc17492cb2e4). Üçgen sayısı ve dokuları küçültüldü, halkası ayrıldı. | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| Sonda | Unity'nin hazır 3D şekli | Unity kullanım koşulları |
| Yazı tipi | Liberation Sans | SIL Open Font License 1.1 |

Hazır müzik ya da Asset Store paketi kullanılmadı.

## Yapay zekâ kullanımı

Oyun Claude (Anthropic) yardımıyla geliştirildi. Ayrıntılı beyan proje portfolyosundadır.
