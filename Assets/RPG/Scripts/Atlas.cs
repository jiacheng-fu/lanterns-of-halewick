using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Where everything in the world is, gathered from every scene by the editor (RPG > Draw maps), so quests can be followed from anywhere.
    [Serializable] public class Atlas
    {
        [Serializable] public class Spot { public string scene, kind, id, extra, needs, label; public Vector3 pos, size; }   // ox, oz: where the sheet lies on the map of the whole country. kind: npc, item, boss, area, way, spawn
        [Serializable] public class Sheet { public string scene; public float x, z, w, h, ox, oz; public Rect Area => new Rect(x, z, w, h); }
        public List<Spot> spots = new List<Spot>(); public List<Sheet> sheets = new List<Sheet>(); static Atlas me; static readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        public static Atlas I { get { if (me == null) { var t = Resources.Load<TextAsset>("Maps/atlas"); me = t ? JsonUtility.FromJson<Atlas>(t.text) : new Atlas(); } return me; } }
        public static Sheet Of(string scene) => I.sheets.FirstOrDefault(s => s.scene == scene);
        public static Texture2D Art(string scene) { if (!art.TryGetValue(scene, out var t) || !t) art[scene] = t = Resources.Load<Texture2D>("Maps/" + scene); return t; }
        public static string Name(string scene) => scene == "game" ? "Port Halewick" : scene == "Whisperwood" ? "The Whisperwood" : Land.Of(scene)?.Title ?? scene;
        /// The room a point is in: every interior shares one scene, sixty metres apart.
        public static string Node(string scene, Vector3 p) => scene == "Interiors" ? "Interiors " + Mathf.RoundToInt(p.x / 60) : scene;
    }
}
