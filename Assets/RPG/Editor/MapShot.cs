using System.Linq; using RPG; using UnityEditor.SceneManagement; using UnityEngine;

/// Top-down pictures of every area at one scale (5 pixels a unit), for stitching into a world map. South is up.
public static class MapShot
{
    public static void Run()
    {
        foreach (var (s, x0, x1, z0, z1) in new[] { ("game", 80f, 345f, 10f, 330f), ("Whisperwood", -45f, 285f, -45f, 345f), ("Greenhollow", -45f, 265f, -45f, 345f), ("Saltcove", -45f, 265f, -45f, 345f), ("Frostpeak", -45f, 265f, -45f, 365f), ("Suncleft", -45f, 265f, -45f, 345f), ("Fenmere", -45f, 265f, -45f, 295f) }.Concat(WorldBuilder.Plots.Select(p => (p.id, -45f, p.w + 45f, -45f, p.l + 45f))))
        {
            EditorSceneManager.OpenScene($"Assets/Scenes/{s}.unity"); foreach (var p in Object.FindObjectsOfType<ParticleSystem>()) p.gameObject.SetActive(false); RenderSettings.fog = false; QualitySettings.shadowDistance = 600; QualitySettings.lodBias = 50;
            var t = Object.FindObjectOfType<Terrain>(); if (t) { t.detailObjectDistance = 250; t.basemapDistance = 1000; }
            var g = new GameObject("tmpcam"); var c = g.AddComponent<Camera>(); c.orthographic = true; c.orthographicSize = (z1 - z0) / 2; c.transform.SetPositionAndRotation(new Vector3((x0 + x1) / 2, 150, (z0 + z1) / 2), Quaternion.Euler(90, 180, 0)); c.farClipPlane = 400; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = new Color(.13f, .24f, .29f);
            Survey.Shot(c, $"map_{s}.jpg", (int)((x1 - x0) * 5), (int)((z1 - z0) * 5)); Object.DestroyImmediate(g);
        }
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
    }
    /// Wide pictures of the villages.
    public static void Villages()
    {
        foreach (var (s, p) in new[] { ("Greenhollow", new Vector3(112, 6, 208)), ("Saltcove", new Vector3(106, 6, 198)), ("Frostpeak", new Vector3(111, 5, 228)), ("Suncleft", new Vector3(106, 7, 222)), ("Fenmere", new Vector3(100, 6, 165)) }) { EditorSceneManager.OpenScene($"Assets/Scenes/{s}.unity"); Shader.SetGlobalFloat("_Night", 0); RenderSettings.fog = false; QualitySettings.shadowDistance = 200; Survey.View($"wide_{s}.jpg", p, 180, 30, 52); var v = s == "Greenhollow" ? new Vector3(112, 7, 203) : s == "Saltcove" ? new Vector3(106, 7, 189) : new Vector3(106, 6, 227); Survey.View($"step_{s}.jpg", v, 180, 24, 17); Survey.View($"high_{s}.jpg", v + new Vector3(-14, 3, -4), 180, 24, 17); }
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
    }
}
