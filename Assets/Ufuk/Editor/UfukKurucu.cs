using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// Menüden Ufuk > Sahneyi Kur: oyunun sahnesini baştan sona kurar.
public static class UfukKurucu
{
    const string Kok = "Assets/Ufuk";

    [MenuItem("Ufuk/Sahneyi Kur")]
    public static void Kur()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("Önce oyunu durdur, sonra sahneyi kur."); return; }
        // Açık sahnede kaydedilmemiş iş varsa önce sorar.
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Shader gokShader = Shader.Find("Ufuk/KaraDelikGokyuzu");
        if (gokShader == null) { Debug.LogError("KaraDelikGokyuzu shader'ı bulunamadı."); return; }

        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (!AssetDatabase.IsValidFolder(Kok + "/Materyaller")) AssetDatabase.CreateFolder(Kok, "Materyaller");

        // --- Materyaller ---
        bool urp = GraphicsSettings.currentRenderPipeline != null;
        Shader isikli = Shader.Find("Ufuk/Gemi");
        Shader isiksiz = Shader.Find(urp ? "Universal Render Pipeline/Unlit" : "Unlit/Color");
        Material gok = Materyal("Gokyuzu", gokShader, Color.white);
        Material govdeMat = Materyal("GemiGovde", isikli, new Color(0.78f, 0.8f, 0.84f));
        Material kanatMat = Materyal("GemiKanat", isikli, new Color(0.2f, 0.23f, 0.3f));
        Material motorMat = Materyal("MotorIsigi", isiksiz, new Color(0.55f, 0.85f, 1f));
        Material sondaMat = Materyal("Sonda", isiksiz, Color.white);
        Material cizgiMat = Materyal("Hologram", Shader.Find("Sprites/Default"), Color.white);

        // --- Gökyüzü ---
        RenderSettings.skybox = gok;

        // --- Kamera ---
        GameObject kamObj = new GameObject("Ana Kamera");
        kamObj.tag = "MainCamera";
        Camera kam = kamObj.AddComponent<Camera>();
        kam.clearFlags = CameraClearFlags.Skybox;
        kam.fieldOfView = 70f;
        kam.nearClipPlane = 0.1f;
        kam.farClipPlane = 1000f;
        kamObj.AddComponent<AudioListener>();
        KameraTakip takip = kamObj.AddComponent<KameraTakip>();

        // --- Gemi: hazır şekillerden basit gemi. Ayrıntılı model varsa oyun başlarken GemiGorunumu takar. ---
        GameObject gemiObj = new GameObject("Gemi");
        Gemi gemi = gemiObj.AddComponent<Gemi>();
        GameObject basit = new GameObject("Basit Gemi");
        basit.transform.SetParent(gemiObj.transform, false);
        Parca(PrimitiveType.Capsule, "Govde", basit.transform, new Vector3(0, 0, 0), new Vector3(90, 0, 0), new Vector3(0.34f, 0.62f, 0.26f), govdeMat);
        Parca(PrimitiveType.Sphere, "Kokpit", basit.transform, new Vector3(0, 0.1f, 0.22f), Vector3.zero, new Vector3(0.2f, 0.16f, 0.36f), kanatMat);
        Parca(PrimitiveType.Cube, "SagKanat", basit.transform, new Vector3(0.42f, 0, -0.2f), new Vector3(0, 24, 0), new Vector3(0.66f, 0.03f, 0.3f), kanatMat);
        Parca(PrimitiveType.Cube, "SolKanat", basit.transform, new Vector3(-0.42f, 0, -0.2f), new Vector3(0, -24, 0), new Vector3(0.66f, 0.03f, 0.3f), kanatMat);
        Parca(PrimitiveType.Cube, "Kuyruk", basit.transform, new Vector3(0, 0.2f, -0.42f), new Vector3(-28, 0, 0), new Vector3(0.03f, 0.3f, 0.24f), kanatMat);
        gemi.motorIsigi = Parca(PrimitiveType.Sphere, "Motor", gemiObj.transform, new Vector3(0, 0, -0.66f), Vector3.zero, Vector3.one * 0.2f, motorMat).transform;
        gemiObj.transform.position = new Vector3(12f * Fizik.R, 0, 0);
        takip.gemi = gemi;
        GemiGorunumu gorunum = gemiObj.AddComponent<GemiGorunumu>();
        gorunum.gemi = gemi;
        gorunum.basitGemi = basit;

        // --- Sonda ---
        GameObject sondaObj = Parca(PrimitiveType.Sphere, "Sonda", null, Vector3.zero, Vector3.zero, Vector3.one, sondaMat);
        Sonda sonda = sondaObj.AddComponent<Sonda>();
        sonda.govde = sondaObj.GetComponent<Renderer>();
        sonda.kamera = kamObj.transform;

        // --- Yönetici ve arayüz ---
        GameObject yonObj = new GameObject("Oyun Yoneticisi");
        GorevYoneticisi y = yonObj.AddComponent<GorevYoneticisi>();
        y.gemi = gemi;
        y.sonda = sonda;
        y.kamera = takip;
        y.gokyuzu = gok;
        y.halka = HalkaKur("Uyari Halkasi", cizgiMat);
        y.sinyalIc = HalkaKur("Icteki Sinyal", cizgiMat);
        y.sinyalDis = HalkaKur("Distaki Sinyal", cizgiMat);
        y.ses = yonObj.AddComponent<Sesler>();
        Arayuz arayuz = yonObj.AddComponent<Arayuz>();
        arayuz.y = y;
        arayuz.yaziTipi = AssetDatabase.LoadAssetAtPath<Font>(Kok + "/Yazi/LiberationSans-Regular.ttf");

        takip.Uygula();

        // --- Kaydet ve oyun listesine ekle ---
        string yol = Kok + "/Ufuk.unity";
        EditorSceneManager.SaveScene(sahne, yol);
        var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!liste.Exists(s => s.path == yol))
        {
            liste.Add(new EditorBuildSettingsScene(yol, true));
            EditorBuildSettings.scenes = liste.ToArray();
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Ufuk sahnesi hazır. Play'e basabilirsin.");
    }

    static Material Materyal(string ad, Shader shader, Color renk)
    {
        string yol = Kok + "/Materyaller/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, yol); }
        else m.shader = shader;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
        if (m.HasProperty("_Color")) m.SetColor("_Color", renk);
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Parca(PrimitiveType tur, string ad, Transform ebeveyn, Vector3 konum, Vector3 aci, Vector3 boy, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(tur);
        g.name = ad;
        Object.DestroyImmediate(g.GetComponent<Collider>());
        if (ebeveyn != null) g.transform.SetParent(ebeveyn, false);
        g.transform.localPosition = konum;
        g.transform.localRotation = Quaternion.Euler(aci);
        g.transform.localScale = boy;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    static Halka HalkaKur(string ad, Material mat)
    {
        GameObject g = new GameObject(ad);
        LineRenderer l = g.AddComponent<LineRenderer>();
        l.sharedMaterial = mat;
        l.shadowCastingMode = ShadowCastingMode.Off;
        l.receiveShadows = false;
        return g.AddComponent<Halka>();
    }
}
