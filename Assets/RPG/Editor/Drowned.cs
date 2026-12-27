using System.Linq; using UnityEngine;

/// Finds scenery that lies wholly under water, where it can hardly be meant to be.
public static class Drowned
{
    public static void All()
    {
        int fails = 0; foreach (var scene in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Suncleft", "Fenmere" })
        {
            Scout.Open(scene); var waters = Object.FindObjectsOfType<MeshRenderer>().Where(r => r.enabled && r.sharedMaterial && r.sharedMaterial.shader.name == "RPG/Water").ToList(); var land = Object.FindObjectsOfType<Terrain>(); int n = 0;
            foreach (var t in GameObject.Find("Scenery") ? GameObject.Find("Scenery").transform.Cast<Transform>().ToList() : new System.Collections.Generic.List<Transform>())
            {
                if (t.name.StartsWith("Keep") || t.name.StartsWith("Rock") || t.name.Contains("life") || t.name.Contains("Dress")) continue; var rs = t.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !(r is ParticleSystemRenderer) && !waters.Contains(r)).ToList(); if (rs.Count == 0) continue; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); if (b.size.magnitude < .5f) continue;
                foreach (var w in waters) { var a = w.bounds; if (b.center.x < a.min.x || b.center.x > a.max.x || b.center.z < a.min.z || b.center.z > a.max.z || b.max.y > a.max.y + .05f) continue; var over = land.FirstOrDefault(l => { var q = b.center - l.transform.position; return q.x > 0 && q.z > 0 && q.x < l.terrainData.size.x && q.z < l.terrainData.size.z; }); if (over && over.SampleHeight(b.center) + over.transform.position.y > a.max.y) continue; n++; Debug.Log($"[RPG] drowned {scene}: {t.name} at {t.position}, top {b.max.y:0.0} under water at {a.max.y:0.0}"); break; }
            }
            fails += n; Debug.Log($"[RPG] {(n == 0 ? "PASS" : "FAIL")} drowned {scene}: {n}, {waters.Count} waters");
        }
        Debug.Log($"[RPG] drowned: {fails} failures");
    }
}
