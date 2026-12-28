using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.AI;
/// Builds the walkable area for a scene from its colliders. Water is always off limits.
public static class NavBake
{
    public static NavMeshData Bake(string asset, Bounds area, float waterTop, IEnumerable<GameObject> skip = null, System.Func<Vector2, bool> off = null, float slope = 42, IEnumerable<Bounds> pits = null)
    {
        Clutter.Clear(); Sizes.Fit(); Physics.SyncTransforms(); var src = new List<NavMeshBuildSource>();
        var marks = (skip ?? new GameObject[0]).Where(g => g).Select(g => new NavMeshBuildMarkup { root = g.transform, ignoreFromBuild = true }).ToList();
        NavMeshBuilder.CollectSources(area, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, marks, src);
        if (waterTop > -999) src.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.ModifierBox, area = 1, size = new Vector3(4000, 60, 4000), transform = Matrix4x4.TRS(new Vector3(area.center.x, waterTop - 30, area.center.z), Quaternion.identity, Vector3.one) });
        src.AddRange(Buildings()); foreach (var b in pits ?? new Bounds[0]) src.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.ModifierBox, area = 1, size = b.size, transform = Matrix4x4.Translate(b.center) });
        foreach (var f in Object.FindObjectsOfType<ParticleSystem>().Where(f => f.name == "Fire")) src.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.ModifierBox, area = 1, size = new Vector3(.9f, 2.4f, .9f), transform = Matrix4x4.Translate(f.transform.position) });   // nobody walks through a fire
        if (off != null) for (float z = area.min.z; z < area.max.z; z += 3)
        {   // places outside the designed area, as one long block per run
            float from = float.NaN; for (float x = area.min.x; x <= area.max.x + 3; x += 3) { bool bad = x < area.max.x && off(new Vector2(x + 1.5f, z + 1.5f)); if (bad && float.IsNaN(from)) from = x; if (!bad && !float.IsNaN(from)) { src.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.ModifierBox, area = 1, size = new Vector3(x - from, 400, 3), transform = Matrix4x4.Translate(new Vector3((from + x) / 2, 0, z + 1.5f)) }); from = float.NaN; } }
        }
        var s = NavMesh.GetSettingsByID(0); s.agentRadius = .38f; s.agentHeight = 1.7f; s.agentClimb = .62f; s.agentSlope = slope; s.overrideVoxelSize = s.overrideTileSize = true; s.minRegionArea = 6;
        s.voxelSize = .09f; s.tileSize = 128; s.buildHeightMesh = true;   // coarser grids lose the height of some bridge decks, so people sink through them; finer ones make long paths give up half way. Footing.All checks both
        var d = NavMeshBuilder.BuildNavMeshData(s, src, area, Vector3.zero, Quaternion.identity); d.name = Path.GetFileNameWithoutExtension(asset);
        AssetDatabase.DeleteAsset(asset); AssetDatabase.CreateAsset(d, asset); AssetDatabase.SaveAssets(); return d;
    }
    /// Solid blocks covering each building's ground floor, so nobody walks inside walls or onto roofs.
    static IEnumerable<NavMeshBuildSource> Buildings()
    {
        var roots = new HashSet<GameObject>(Object.FindObjectsOfType<BoxCollider>().Select(c => PrefabUtility.GetOutermostPrefabInstanceRoot(c.gameObject)).Where(g => g && (g.name.StartsWith("House") || g.name.StartsWith("Outhouse"))));
        foreach (var g in roots)
        {
            var cs = g.GetComponentsInChildren<BoxCollider>().Where(c => !c.isTrigger).ToList(); float floor = cs.Min(c => c.bounds.min.y); bool any = false; var box = new Bounds(); var inv = Matrix4x4.TRS(g.transform.position, g.transform.rotation, Vector3.one).inverse;
            foreach (var c in cs.Where(c => c.bounds.min.y < floor + 1.4f && c.bounds.size.y > 1.2f)) for (int i = 0; i < 8; i++)
            { var p = inv.MultiplyPoint3x4(c.transform.TransformPoint(c.center + Vector3.Scale(c.size, new Vector3((i & 1) - .5f, (i >> 1 & 1) - .5f, (i >> 2 & 1) - .5f)))); if (!any) { box = new Bounds(p, Vector3.zero); any = true; } else box.Encapsulate(p); }
            if (!any) continue; box.min = new Vector3(box.min.x, box.min.y - .5f, box.min.z); box.max = new Vector3(box.max.x, box.max.y + 25, box.max.z);
            yield return new NavMeshBuildSource { shape = NavMeshBuildSourceShape.ModifierBox, area = 1, size = box.size, transform = Matrix4x4.TRS(g.transform.position, g.transform.rotation, Vector3.one) * Matrix4x4.Translate(box.center) };
        }
    }
    /// Writes every reachable grid point from a start position, for map checking.
    public static int Dump(string file, Vector3 start, Bounds b, float step)
    {
        NavMesh.SamplePosition(start, out var s, 5, NavMesh.AllAreas); var path = new NavMeshPath(); var lines = new List<string>(); int ok = 0;
        for (float x = b.min.x; x < b.max.x; x += step) for (float z = b.min.z; z < b.max.z; z += step) for (float y = 1; y < 24; y += 2)
        {
            if (!NavMesh.SamplePosition(new Vector3(x, y, z), out var h, 1.01f, NavMesh.AllAreas) || Mathf.Abs(h.position.x - x) > .3f || Mathf.Abs(h.position.z - z) > .3f) continue;
            bool r = NavMesh.CalculatePath(s.position, h.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete; if (r) ok++; lines.Add($"{x:0.0} {h.position.y:0.0} {z:0.0} {(r ? 1 : 0)}");
        }
        File.WriteAllLines(Path.Combine(Survey.Out, file), lines); return ok;
    }
    public static void TestTown()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/game.unity"); var skip = Object.FindObjectsOfType<GameObject>().Where(g => g.name == "Plane" || g.name.StartsWith("goofy") || g.name.StartsWith("waterGate") || g.name.StartsWith("Dialogue") || g.name == "Player" || g.name.StartsWith("Edge (1)") || g.name == "endTrigger").ToList();
        var b = new Bounds(new Vector3(225, 10, 150), new Vector3(230, 40, 270)); Directory.CreateDirectory("Assets/RPG/Nav"); var d = Bake("Assets/RPG/Nav/TestNav.asset", b, 1.05f, skip);
        NavMesh.RemoveAllNavMeshData(); NavMesh.AddNavMeshData(d); Debug.Log("[RPG] reachable " + Dump("nav.txt", new Vector3(191, 2.5f, 192), b, 1.5f)); Dump("nav_dock.txt", new Vector3(191, 2.5f, 192), new Bounds(new Vector3(196, 3, 188), new Vector3(12, 8, 16)), .5f);
        foreach (var c in Physics.OverlapBox(new Vector3(196, 4.2f, 188), new Vector3(3, 1.6f, 5))) Debug.Log($"[RPG] {c.transform.root.name}/{c.name} {c.GetType().Name} min {c.bounds.min} max {c.bounds.max} trig {c.isTrigger}");
        Survey.View("dock.jpg", new Vector3(195.5f, 3, 189), 180, 45, 13); AssetDatabase.DeleteAsset("Assets/RPG/Nav/TestNav.asset");
    }
}
