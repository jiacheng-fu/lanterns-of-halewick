using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;
/// Renders maps and views of a scene to image files for planning.
public static class Survey
{
    public static string Out => System.Environment.GetEnvironmentVariable("RPG_OUT") ?? Path.GetTempPath();
    public static void Shot(Camera c, string file, int w, int h)
    {
        var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 }; c.targetTexture = rt; c.Render(); RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply();
        File.WriteAllBytes(Path.Combine(Out, file), t.EncodeToJPG(88)); RenderTexture.active = null; c.targetTexture = null; Object.DestroyImmediate(t); Object.DestroyImmediate(rt);
    }
    public static void Top(string file, float cx, float cz, float half, int px = 1400, float y = 120)
    {
        var g = new GameObject("tmpcam"); var c = g.AddComponent<Camera>(); c.orthographic = true; c.orthographicSize = half; c.transform.SetPositionAndRotation(new Vector3(cx, y, cz), Quaternion.Euler(90, 180, 0)); c.farClipPlane = 400; Shot(c, file, px, px); Object.DestroyImmediate(g);
    }
    public static void View(string file, Vector3 p, float yaw = 180, float pitch = 30, float dist = 15, float fov = 45)
    { var g = new GameObject("tmpcam"); var c = g.AddComponent<Camera>(); c.fieldOfView = fov; c.farClipPlane = 600; var q = Quaternion.Euler(pitch, yaw, 0); c.transform.SetPositionAndRotation(p + Vector3.up - q * Vector3.forward * dist, q); Shot(c, file, 1280, 720); Object.DestroyImmediate(g); }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/game.unity"); var sb = new StringBuilder();
        var t = Object.FindObjectOfType<Terrain>(); sb.AppendLine($"terrain {t.transform.position} size {t.terrainData.size} hm {t.terrainData.heightmapResolution} layers {t.terrainData.terrainLayers.Length} trees {t.terrainData.treeInstanceCount} asset {AssetDatabase.GetAssetPath(t.terrainData)}");
        var rs = Object.FindObjectsOfType<MeshRenderer>(); var b = rs.Where(r => r.name != "Plane").Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; }); sb.AppendLine($"renderers {rs.Length} bounds {b.min} {b.max}");
        sb.AppendLine("roots " + string.Join(", ", t.gameObject.scene.GetRootGameObjects().GroupBy(g => g.name.Split(' ')[0]).Select(g => g.Key + "x" + g.Count())));
        foreach (var g in rs.GroupBy(r => { var p = PrefabUtility.GetNearestPrefabInstanceRoot(r.gameObject); return p ? PrefabUtility.GetCorrespondingObjectFromSource(p).name : r.name; }).OrderByDescending(g => g.Count()))
        { var r = g.First(); sb.AppendLine($"{g.Key} x{g.Count()} size {r.bounds.size} collider {(g.Count(x => x.GetComponent<Collider>() || x.GetComponentInParent<Collider>()))} {(r.GetComponent<Collider>() ? r.GetComponent<Collider>().GetType().Name : "")} layer {r.gameObject.layer}"); }
        sb.AppendLine("lights " + string.Join("; ", Object.FindObjectsOfType<Light>().GroupBy(l => l.type + " " + l.lightmapBakeType + " " + l.color + " " + l.intensity).Select(g => g.Key + " x" + g.Count())));
        sb.AppendLine($"lightmaps {LightmapSettings.lightmaps.Length} colorspace {PlayerSettings.colorSpace} sun rot {Object.FindObjectsOfType<Light>().First(l => l.type == LightType.Directional).transform.eulerAngles}");
        foreach (var c in Object.FindObjectsOfType<MonoBehaviour>().GroupBy(m => m ? m.GetType().Name : "MISSING")) sb.AppendLine($"script {c.Key} x{c.Count()}");
        File.WriteAllText(Path.Combine(Out, "survey.txt"), sb.ToString());
        Top("top_all.jpg", b.center.x, b.center.z, Mathf.Max(b.extents.x, b.extents.z) + 5); Top("top_town.jpg", 215, 150, 65, 1800);
        View("before_start.jpg", new Vector3(191, 2.5f, 192)); View("before_town.jpg", new Vector3(203, 4.5f, 160)); View("before_a.jpg", new Vector3(245, 4.5f, 150)); View("before_b.jpg", new Vector3(195, 4.5f, 110));
    }
}
