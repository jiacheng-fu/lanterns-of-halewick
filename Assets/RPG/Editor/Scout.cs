using System.Linq; using RPG; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.AI;
/// Renders what the player would see at each spawn point and place in a scene, for checking.
public static class Scout
{
    public static void At(string file, Vector3 p)
    {
        var c = Camera.main; var r = c.GetComponent<CameraRig>(); var q = Quaternion.Euler(r.pitch, r.yaw, 0); GameObject.Find("Player").transform.position = p; c.transform.SetPositionAndRotation(p + Vector3.up * r.height - q * Vector3.forward * r.distance * CameraRig.Lens(c), q); foreach (var s in Object.FindObjectsOfType<SpriteRenderer>()) if (s.GetComponentInParent<IconSprite>() == null) s.transform.rotation = Quaternion.Euler(0, r.yaw, 0);
        var hide = CameraRig.Blockers(p, c).Distinct().ToList(); foreach (var b in hide) b.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; Survey.Shot(c, file, 1280, 720); foreach (var b in hide) b.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
    }
    public static void Open(string s) { EditorSceneManager.OpenScene("Assets/Scenes/" + s + ".unity"); NavMesh.RemoveAllNavMeshData(); var z = Object.FindObjectOfType<Zone>(); if (z && z.navMesh) NavMesh.AddNavMeshData(z.navMesh); Physics.SyncTransforms(); }
    public static void Rooms() { WorldBuilder.BuildInside(); Open("Interiors"); foreach (var p in Object.FindObjectsOfType<Place>()) At($"in_{Mathf.RoundToInt(p.transform.position.x / 60)}.jpg", p.transform.position); }
    public static void Reach() { EditorSceneManager.OpenScene("Assets/Scenes/game.unity"); NavMesh.RemoveAllNavMeshData(); NavMesh.AddNavMeshData(UnityEditor.AssetDatabase.LoadAssetAtPath<NavMeshData>("Assets/RPG/Nav/Town.asset")); Debug.Log("[RPG] reach " + NavBake.Dump("nav.txt", new Vector3(204, 4.2f, 165), new Bounds(new Vector3(245, 10, 150), new Vector3(170, 40, 250)), 2)); }
    /// One picture at every spawn, boss, door and person, so new areas can be checked quickly.
    public static void Wild() { foreach (var s in new[] { "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak" }) { Open(s); var tr = Object.FindObjectOfType<Terrain>().terrainData.size; Survey.Top($"top_{s}.jpg", tr.x / 2, tr.z / 2, tr.z / 2 + 5, 1000, 200); int n = 0; foreach (var o in new[] { GameObject.Find(s == "Whisperwood" ? "TownSpawn" : s == "Greenhollow" ? "TownRoad" : s == "Saltcove" ? "Pier" : "ValleyRoad").transform }.Concat(Object.FindObjectsOfType<Door>().Select(d => d.transform)).Concat(Object.FindObjectsOfType<BossSpot>().Select(b => b.transform)).Concat(Object.FindObjectsOfType<Animal>().Take(4).Select(b => b.transform)).Concat(Object.FindObjectsOfType<Pickup>().Take(3).Select(b => b.transform))) At($"wd_{s}_{n++}.jpg", o.position + Vector3.forward * 2); } }
    public static void TownShots() { Open("game"); int n = 0; foreach (var o in Object.FindObjectsOfType<Door>().Select(d => d.transform.position).Concat(new[] { new Vector3(196, 3, 196), new Vector3(208, 4.2f, 163), new Vector3(255, 4.2f, 181), new Vector3(308, 11.5f, 52) })) At($"td_{n++}.jpg", o + Vector3.forward); EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); Survey.Shot(Camera.main, "td_title.jpg", 1280, 720); }
    public static void AllShots() { Wild(); TownShots(); }
}
