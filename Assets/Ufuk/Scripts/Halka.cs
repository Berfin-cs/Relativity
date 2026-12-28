using UnityEngine;

/// Kara deliğin çevresine verilen yarıçapta hologram bir çember çizer.
/// "normal" çemberin baktığı yöndür: yukarı ise yatay, kameraya ise tam karşıdan görünür.
[RequireComponent(typeof(LineRenderer))]
public class Halka : MonoBehaviour
{
    const int Nokta = 160;
    LineRenderer cizgi;

    void Awake()
    {
        cizgi = GetComponent<LineRenderer>();
        cizgi.loop = true;
        cizgi.useWorldSpace = true;
        cizgi.positionCount = Nokta;
        Gizle();
    }

    public void Goster(float r, Color renk, float kalinlik, Vector3 normal)
    {
        // Çemberin düzlemini geren, birbirine dik iki yön
        Vector3 a1 = Vector3.Cross(normal, new Vector3(0f, 0f, 1f)).normalized;
        Vector3 a2 = Vector3.Cross(normal, a1).normalized;
        cizgi.enabled = true;
        cizgi.startColor = cizgi.endColor = renk;
        cizgi.startWidth = cizgi.endWidth = kalinlik;
        for (int i = 0; i < Nokta; i++)
        {
            float a = i * 2f * Mathf.PI / Nokta;
            cizgi.SetPosition(i, (a1 * Mathf.Cos(a) + a2 * Mathf.Sin(a)) * r);
        }
    }

    public void Gizle() { cizgi.enabled = false; }
}
