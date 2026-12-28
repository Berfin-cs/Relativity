using UnityEngine;

/// Gemiyi arkadan izler. Kara delik gökyüzünü kapladıkça kamera
/// yukarı döner ki gölgenin kenarı hep kadrajda kalsın.
public class KameraTakip : MonoBehaviour
{
    public Gemi gemi;
    public float mesafe = 4f;
    float yatay, dikey;

    void LateUpdate()
    {
        if (gemi == null) return;
        if (Girdi.SagTus)
        {
            Vector2 f = Girdi.Fare;
            yatay += f.x * 3f;
            dikey = Mathf.Clamp(dikey + f.y * 3f, -70f, 70f);
        }
        mesafe = Mathf.Clamp(mesafe * (1f - 0.12f * Girdi.Teker), 2.5f, 40f);
        Uygula();
    }

    public void Sifirla() { yatay = 0f; dikey = 0f; mesafe = 4f; Uygula(); }

    public void Uygula()
    {
        if (gemi == null) return;
        Vector3 iceri = -gemi.transform.position.normalized;
        Vector3 yan = Vector3.Cross(Vector3.up, iceri);

        float kalkis = Mathf.Max(0f, Fizik.GolgeAcisi(gemi.Uzaklik + mesafe * 0.5f) - 14f);
        Vector3 bakis = Quaternion.AngleAxis(yatay, Vector3.up)
                      * Quaternion.AngleAxis(-(kalkis + dikey), yan) * iceri;
        Vector3 yukari = Quaternion.AngleAxis(yatay, Vector3.up)
                      * Quaternion.AngleAxis(-(kalkis + dikey), yan) * Vector3.up;

        // Uzaktan gemi ekranın altında durur; ufka yakınken ortaya alınır ki yazılar önünü kapatmasın.
        float yukseklik = Mathf.Lerp(0.34f, 0.02f, kalkis / 80f);
        Vector3 konum = gemi.transform.position - bakis * mesafe + yukari * (mesafe * yukseklik);
        float enYakin = 1.08f * Fizik.R;
        if (konum.magnitude < enYakin) konum = konum.normalized * enYakin;

        transform.position = konum;
        transform.rotation = Quaternion.LookRotation(bakis, yukari);
    }
}
