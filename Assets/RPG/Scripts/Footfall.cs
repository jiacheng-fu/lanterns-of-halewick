using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Picks the sound of a step by what is really underfoot: grass, a track, paving, planks, snow. Where nothing is known it is the sound the land always had.
    public static class Footfall
    {
        /// Painted ground, by the name of its texture.
        static readonly Dictionary<string, string> painted = new Dictionary<string, string>
        {
            { "meadow", "Grass" }, { "moorgrass", "Grass" }, { "heath", "Leaves" }, { "sedge", "Grass" }, { "stairmoor", "Grass" }, { "track", "DirtyGround" }, { "furrow", "DirtyGround" }, { "bogtrack", "Mud" }, { "bogmoss", "Mud" }, { "sand", "Sand" }, { "wetsand", "Sand" }, { "redsand", "Sand" }, { "hardpan", "DirtyGround" }, { "gravel", "Gravel" }, { "shingle", "Gravel" }, { "redgrit", "Gravel" },
            { "snow", "Snow" }, { "snowpath", "Snow" }, { "cliff", "Rock" }, { "bluerock", "Rock" }, { "redrock", "Rock" }, { "PortPave", "Rock" }, { "FarmPave", "Rock" }, { "CoastPave", "Rock" }, { "DunePave", "Rock" }, { "PeakPave", "Rock" }, { "woodgrass", "Grass" }, { "portgrass", "Grass" }, { "woodtrack", "DirtyGround" }, { "porttrack", "DirtyGround" }, { "ruinPave", "Rock" }, { "Ground1", "Grass" }, { "Ground2", "DirtyGround" }, { "Ground3", "Grass" }
        };
        static readonly (string part, string kind)[] built = { ("wood", "Wood"), ("plank", "Wood"), ("floor", "Wood"), ("deck", "Wood"), ("bridge", "Wood"), ("jetty", "Wood"), ("pier", "Wood"), ("barge", "Wood"), ("beam", "Wood"), ("stone", "Rock"), ("rock", "Rock"), ("brick", "Rock"), ("slab", "Rock"), ("pav", "Rock"), ("tile", "Tile"), ("quay", "Rock"), ("stairplaster", "Rock"), ("iron", "Metal"), ("rug", "Grass"), ("cloth", "Grass") };
        static readonly Dictionary<Object, string> found = new Dictionary<Object, string>(); static TerrainData land; static string[] layers; static int turn;

        /// The kind of ground at a place, or null.
        public static string Under(Vector3 at)
        {
            if (!Physics.Raycast(at + Vector3.up * .9f, Vector3.down, out var h, 2.2f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) return null;
            if (h.collider is TerrainCollider tc)
            {
                var d = tc.terrainData; if (d != land) { land = d; var ls = d.terrainLayers; layers = new string[ls.Length]; for (int i = 0; i < ls.Length; i++) layers[i] = ls[i] && ls[i].diffuseTexture && painted.TryGetValue(ls[i].diffuseTexture.name, out var k) ? k : null; }
                var p = at - tc.transform.position; int x = Mathf.Clamp((int)(p.x / d.size.x * d.alphamapWidth), 0, d.alphamapWidth - 1), z = Mathf.Clamp((int)(p.z / d.size.z * d.alphamapHeight), 0, d.alphamapHeight - 1); var m = d.GetAlphamaps(x, z, 1, 1); int best = 0; for (int i = 1; i < layers.Length; i++) if (m[0, 0, i] > m[0, 0, best]) best = i; return layers.Length > 0 ? layers[best] : null;
            }
            if (found.TryGetValue(h.collider, out var known)) return known; string name = h.collider.name; var r = h.collider.GetComponentInChildren<Renderer>(); if (r && r.sharedMaterial) name = r.sharedMaterial.name + " " + name; name = name.ToLowerInvariant(); string kind = null; foreach (var (part, k) in built) if (name.Contains(part)) { kind = k; break; } return found[h.collider] = kind;
        }
        public static void Step(AudioSource from, AudioClip[] usual, Vector3 at)
        {
            var k = StepBook.I ? StepBook.I.Of(Under(at) ?? "") : null; var c = k != null && k.clips.Length > 0 ? k.clips : usual; int i = Random.Range(0, c.Length); if (i == turn && c.Length > 1) i = (i + 1) % c.Length; turn = i;   // never the same foot twice
            from.pitch = Random.Range(.92f, 1.08f); from.PlayOneShot(c[i], .5f * (k?.vol ?? 1) * Settings.Volume(Settings.Sfx));
        }
        public static void Forget() { found.Clear(); land = null; }
    }
}
