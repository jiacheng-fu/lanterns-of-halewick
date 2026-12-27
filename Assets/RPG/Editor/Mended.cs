using System.Linq; using UnityEngine;
/// Looks through every scene for things drawn with no material, a broken shader or no shape. Those show up bright pink or not at all.
public static class Mended
{
    public static void All()
    {
        int all = 0; foreach (var s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere", "Interiors", "MainMenu" })
        {
            Scout.Open(s); int bad = 0; void No(Component c, string why) { if (bad++ < 12) Debug.Log($"[RPG] BROKEN {s}: {c.name} at {c.transform.position}, {why}"); }
            foreach (var r in Object.FindObjectsOfType<Renderer>(true))
            {
                if (r is ParticleSystemRenderer q && q.renderMode == ParticleSystemRenderMode.None || r is SpriteRenderer) continue; if (r is MeshRenderer && r.TryGetComponent(out MeshFilter f) && !f.sharedMesh) { No(r, "no shape"); continue; }
                if (r is ParticleSystemRenderer ? !r.sharedMaterial : r.sharedMaterials.Length == 0 || r.sharedMaterials.Any(m => !m)) No(r, "no material"); else if (r.sharedMaterials.FirstOrDefault(m => m && (!m.shader || m.shader.name.Contains("InternalError") || !m.shader.isSupported)) is Material b) No(r, "broken shader in " + b.name);
            }
            foreach (var t in Object.FindObjectsOfType<Terrain>()) if (t.terrainData.terrainLayers.Any(l => !l || !l.diffuseTexture)) No(t, "a ground layer is missing");
            Debug.Log($"[RPG] mended {s}: {(bad == 0 ? "PASS" : "FAIL")} {bad} broken"); all += bad;
        }
        if (all > 0) UnityEditor.EditorApplication.Exit(2);
    }
}
