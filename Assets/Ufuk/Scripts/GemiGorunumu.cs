using UnityEngine;

/// Ayrıntılı gemi modeli projede varsa onu takar, yoksa basit gemiyi bırakır.
/// Model: "Sci-Fi Space Station", Helindu, CC BY 4.0. Halkası dönerek mürettebata
/// yapay yerçekimi sağlayacak biçimde tasarlanmış.
public class GemiGorunumu : MonoBehaviour
{
    public Gemi gemi;
    public GameObject basitGemi;
    public string modelAdi = "GemiModeli";     // Resources klasöründeki prefab
    public string halkaAdi = "Halka";        // dönen yaşam halkası
    public float halkaHizi = 12f;              // derece / saniye
    public Vector3 motorYeri = new Vector3(0f, 0f, -1.42f);
    public float motorBoyu = 0.06f;

    Transform halka;

    void Awake()
    {
        GameObject kalip = Resources.Load<GameObject>(modelAdi);
        if (kalip == null) return;

        GameObject model = Instantiate(kalip, transform, false);
        basitGemi.SetActive(false);
        gemi.motorBoyu = motorBoyu;
        gemi.motorIsigi.localPosition = motorYeri;
        foreach (Transform t in model.GetComponentsInChildren<Transform>())
            if (t.name == halkaAdi) halka = t;
    }

    void Update()
    {
        if (halka != null) halka.Rotate(0f, 0f, halkaHizi * Time.deltaTime, Space.Self);
    }
}
