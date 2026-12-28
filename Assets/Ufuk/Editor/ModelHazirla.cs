using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Menüden Ufuk > Gemi Modelini Hazırla.
/// Istasyon klasöründeki OBJ ve dokulardan oyunun kullanacağı prefab'ı kurar.
/// Model: "Sci-Fi Space Station", Helindu, CC BY 4.0 (ayrıntı: Istasyon/KAYNAK.txt)
public static class ModelHazirla
{
    const string Kok = "Assets/Ufuk/Istasyon";
    const float Olcek = 0.235f;                                  // 11,8 birim → yaklaşık 2,8 birim
    static readonly Vector3 Merkez = new Vector3(0f, 0f, 0.76f);

    [MenuItem("Ufuk/Gemi Modelini Hazırla")]
    public static void Hazirla()
    {
        GameObject asil = AssetDatabase.LoadAssetAtPath<GameObject>(Kok + "/Istasyon.obj");
        if (asil == null) { Debug.LogError("Model bulunamadı: " + Kok + "/Istasyon.obj"); return; }
        KlasorAc("Materyaller");
        KlasorAc("Resources");

        GameObject kok = new GameObject("GemiModeli");
        Transform govde = Bos("Govde", kok.transform);
        govde.localScale = Vector3.one * Olcek;
        govde.localPosition = -Merkez * Olcek;
        Transform halka = Bos("Halka", govde);                   // kendi ekseninde döner

        var hazir = new Dictionary<string, Material>();
        foreach (MeshFilter f in asil.GetComponentsInChildren<MeshFilter>())
        {
            // Parça adları "Govde_Palet", "Halka_Doku2" gibi: önce grup, sonra materyal.
            string[] ad = f.sharedMesh.name.Split('_');
            if (ad.Length < 2) { Debug.LogError("Beklenmeyen parça adı: " + f.sharedMesh.name); continue; }
            if (!hazir.ContainsKey(ad[1])) hazir[ad[1]] = Materyal(ad[1]);
            Transform p = Bos(f.sharedMesh.name, ad[0] == "Halka" ? halka : govde);
            p.gameObject.AddComponent<MeshFilter>().sharedMesh = f.sharedMesh;
            p.gameObject.AddComponent<MeshRenderer>().sharedMaterial = hazir[ad[1]];
        }

        PrefabUtility.SaveAsPrefabAsset(kok, Kok + "/Resources/GemiModeli.prefab");
        Object.DestroyImmediate(kok);
        AssetDatabase.SaveAssets();
        Debug.Log("Gemi modeli hazır.");
    }

    static Material Materyal(string ad)
    {
        string yol = Kok + "/Materyaller/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(Shader.Find("Ufuk/Gemi")); AssetDatabase.CreateAsset(m, yol); }
        bool palet = ad == "Palet";     // düz renkler: her renk 4×4 piksellik bir kare
        m.SetTexture("_MainTex", Doku(ad + "_Renk", true, false, palet));
        m.SetTexture("_BumpMap", Doku(ad + "_Normal", false, true, palet));
        m.SetTexture("_MetalTex", Doku(ad + "_Metal", false, false, palet));
        m.SetTexture("_IsikTex", Doku(ad + "_Isik", true, false, palet));
        EditorUtility.SetDirty(m);
        return m;
    }

    static Texture2D Doku(string ad, bool renk, bool normal, bool palet)
    {
        string yol = Kok + "/Dokular/" + ad + ".png";
        TextureImporter imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) return null;                            // bu materyalde o doku yok
        imp.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        imp.sRGBTexture = renk;
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.filterMode = palet ? FilterMode.Point : FilterMode.Trilinear;
        imp.mipmapEnabled = !palet;
        imp.anisoLevel = palet ? 1 : 4;
        imp.textureCompression = palet ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
    }

    static Transform Bos(string ad, Transform ust)
    {
        Transform t = new GameObject(ad).transform;
        t.SetParent(ust, false);
        return t;
    }

    static void KlasorAc(string ad)
    {
        if (!AssetDatabase.IsValidFolder(Kok + "/" + ad)) AssetDatabase.CreateFolder(Kok, ad);
    }
}
