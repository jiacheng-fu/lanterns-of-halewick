using System.Collections.Generic; using System.Globalization; using System.IO; using System.Linq; using UnityEditor; using UnityEngine;
/// Every material each land is built from: how much of it there is, how fine its picture is per metre, its colour, how busy it is and how much it shines. One line each in stuff_LAND.txt, for Tools/stuff_audit.py.
public static class StuffAudit
{
    static readonly Dictionary<Texture, float[]> seen = new Dictionary<Texture, float[]>();
    /// Mean red, green and blue (as seen on screen), how much brightness varies overall, and how much from one texel to the next.
    static float[] Look(Texture t, bool cut)
    {
        if (!t) return new[] { 1f, 1, 1, 0, 0 }; if (seen.TryGetValue(t, out var k)) return k; const int n = 256; var rt = RenderTexture.GetTemporary(n, n, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(t, rt); var old = RenderTexture.active; RenderTexture.active = rt; var c = new Texture2D(n, n, TextureFormat.RGBA32, false); c.ReadPixels(new Rect(0, 0, n, n), 0, 0); RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); var p = c.GetPixels32(); Object.DestroyImmediate(c);
        double r = 0, g = 0, b = 0, s = 0, s2 = 0, d = 0; int m = 0, e = 0; float L(Color32 q) => (.3f * q.r + .59f * q.g + .11f * q.b) / 255; for (int i = 0; i < p.Length; i++) { var q = p[i]; if (cut && q.a < 128) continue; m++; r += q.r; g += q.g; b += q.b; var l = L(q); s += l; s2 += l * l; if (i % n > 0 && (!cut || p[i - 1].a >= 128)) { d += Mathf.Abs(l - L(p[i - 1])); e++; } }
        if (m == 0) m = 1; if (e == 0) e = 1; return seen[t] = new[] { (float)(r / m / 255), (float)(g / m / 255), (float)(b / m / 255), (float)System.Math.Sqrt(System.Math.Max(0, s2 / m - s / m * s / m)), (float)(d / e) };
    }
    public static void Run()
    {
        var ci = CultureInfo.InvariantCulture; string to = System.Environment.GetEnvironmentVariable("RPG_OUT") ?? ".", only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); Directory.CreateDirectory(to);
        foreach (var land in WorldBuilder.Outdoors.Append("Interiors"))
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(land)) continue; Scout.Open(land); var by = new Dictionary<Material, (double area, double fine, double w, int n, string who, Vector3 at, float big)>(); var dens = new Dictionary<(Mesh, int), (double area, double uv)>();
            foreach (var r in Object.FindObjectsOfType<MeshRenderer>())
            {
                var f = r.GetComponent<MeshFilter>(); if (!r.enabled || !f || !f.sharedMesh) continue; var me = f.sharedMesh; var ms = r.sharedMaterials; for (int i = 0; i < Mathf.Min(ms.Length, me.subMeshCount); i++)
                {
                    if (!ms[i]) continue; if (!dens.TryGetValue((me, i), out var d))
                    {
                        var v = me.vertices; var u = me.uv; var t = me.GetTriangles(i); double a = 0, q = 0; int step = Mathf.Max(1, t.Length / 3 / 4000); for (int k = 0; k + 2 < t.Length; k += 3 * step) { a += Vector3.Cross(v[t[k + 1]] - v[t[k]], v[t[k + 2]] - v[t[k]]).magnitude / 2; if (u.Length == v.Length) { Vector2 x = u[t[k + 1]] - u[t[k]], y = u[t[k + 2]] - u[t[k]]; q += System.Math.Abs(x.x * y.y - x.y * y.x) / 2; } } dens[(me, i)] = d = (a * step, q * step);
                    }
                    var sc = r.transform.lossyScale; double s2 = System.Math.Pow(System.Math.Abs(sc.x * sc.y * sc.z), 2 / 3.0), area = d.area * s2; if (area <= 0) continue; var m = ms[i]; var tex = m.mainTexture; double fine = tex ? System.Math.Sqrt(d.uv * m.mainTextureScale.x * m.mainTextureScale.y * tex.width * tex.height / area) : 0; by.TryGetValue(m, out var o); bool most = area > o.big; by[m] = (o.area + area, o.fine + fine * area, o.w + area, o.n + 1, most ? r.name : o.who, most ? r.bounds.center : o.at, Mathf.Max(o.big, (float)area));
                }
            }
            using (var w = new StreamWriter(to + "/stuff_" + land + ".txt"))
            {
                void Line(string kind, string name, string path, string shader, double area, double fine, Texture t, Color tint, float gloss, bool nor, int n, string who, Vector3 at) { var k = Look(t, kind == "cut"); w.WriteLine(string.Join("\t", new object[] { kind, name, path, shader, area.ToString("F1", ci), fine.ToString("F1", ci), t ? t.name : "-", t ? t.width : 0, (k[0] * tint.r).ToString("F3", ci), (k[1] * tint.g).ToString("F3", ci), (k[2] * tint.b).ToString("F3", ci), k[3].ToString("F3", ci), k[4].ToString("F4", ci), gloss.ToString("F2", ci), nor ? 1 : 0, n, who, at.x.ToString("F0", ci) + "," + at.z.ToString("F0", ci) })); }
                foreach (var (m, o) in by.OrderByDescending(x => x.Value.area)) { float gl = m.HasProperty("_Smoothness") ? m.GetFloat("_Smoothness") : -1; bool cut = m.IsKeywordEnabled("_ALPHATEST_ON") || m.renderQueue >= 2450 && m.renderQueue < 3000; var tint = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.color : Color.white; Line(m.renderQueue >= 3000 ? "clear" : cut ? "cut" : "solid", m.name, AssetDatabase.GetAssetPath(m), m.shader.name, o.area, o.fine / o.w, m.mainTexture, tint, gl, m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap"), o.n, o.who, o.at); }
                foreach (var ter in Terrain.activeTerrains) { var td = ter.terrainData; int i = 0; var al = td.GetAlphamaps(0, 0, td.alphamapWidth, td.alphamapHeight); double cell = td.size.x * td.size.z / al.GetLength(0) / al.GetLength(1); foreach (var l in td.terrainLayers) { double a = 0; for (int y = 0; y < al.GetLength(0); y += 4) for (int x = 0; x < al.GetLength(1); x += 4) a += al[y, x, i] * 16; i++; if (l) Line("ground", l.name, AssetDatabase.GetAssetPath(l), "-", a * cell, l.diffuseTexture ? l.diffuseTexture.width / l.tileSize.x : 0, l.diffuseTexture, new Color(l.diffuseRemapMax.x, l.diffuseRemapMax.y, l.diffuseRemapMax.z), l.smoothness, l.normalMapTexture, 1, "-", Vector3.zero); }
                    foreach (var d in td.detailPrototypes) Line("grass", d.prototype ? d.prototype.name : d.prototypeTexture ? d.prototypeTexture.name : "-", "-", "-", 0, 0, d.prototypeTexture, d.healthyColor, 0, false, 1, "-", Vector3.zero); }
            }
            Debug.Log($"[RPG] stuff {land}: {by.Count} materials");
        }
        Debug.Log("[RPG] DONE stuff");
    }
}
