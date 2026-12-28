using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A fight with a place of its own: a camp round its fire, a nest, a ring of stones that tests you, or a traveller in trouble. They fill up again after a day or two.
    public class Lair : Attraction
    {
        public int squad; public float hours = 40; public GameObject chest; public CharacterSprite soul; public Light flame; readonly List<FieldEnemy> foes = new List<FieldEnemy>(); enum At { Quiet, Live, Won } At at; float next; int wave; float clock, away; bool trial;
        int T => Tier(transform.position); bool Fresh => S.Fresh(id, hours); public override bool Waiting => at != At.Quiet || Fresh; bool Alive => foes.Any(f => f && f.Alive) || Combat.Foes.Any(f => f && f.Alive && f.Engaged && (f.transform.position - transform.position).sqrMagnitude < 400); bool Gone => foes.Any(f => !f && !ReferenceEquals(f, null) && f.hp > 0); bool horn; int began; NpcDef trader; public static readonly List<Lair> Every = new List<Lair>();
        public static bool Near(Vector3 p, float r) => Every.Any(l => l && (l.transform.position - p).sqrMagnitude < r * r);
        protected override void OnEnable() { base.OnEnable(); Every.Add(this); } protected override void OnDisable() { base.OnDisable(); Every.Remove(this); }
        /// Merchants stay by the road for half a day after they are helped.
        bool Open => kind == "rescue" && !Fresh && !S.Fresh(id, 12);
        public override string Prompt => kind == "trial" ? "Touch the standing stone" : kind == "rescue" ? "Talk to the traveller" : "Open the strongbox"; public override Vector3 Position => chest && kind == "camp" ? chest.transform.position : soul ? soul.transform.position : transform.position;
        public override bool Usable => base.Usable && (kind == "trial" ? !trial && Fresh : kind == "rescue" ? at == At.Won || Open : kind == "camp" && at == At.Won);
        void Start() { if (S.Flag("won_" + id) && Fresh) at = At.Won; Show(); }
        void Show()
        {
            if (chest) foreach (var r in chest.GetComponentsInChildren<Renderer>()) r.enabled = at == At.Won || Fresh; if (soul) soul.GetComponent<Renderer>().enabled = Fresh || Open || at == At.Won; if (flame) flame.enabled = trial || kind != "trial" && Waiting;
        }
        static Vector3 Ground(Vector3 p) => NavMesh.SamplePosition(p, out var h, 3, NavMesh.AllAreas) ? h.position : p;
        FieldEnemy Put(EnemyDef e, Vector3 p, bool roam = true) { var f = Combat.Spawn(e, Ground(p), new Bounds(transform.position, new Vector3(roam ? 34 : 22, 400, roam ? 34 : 22))); if (f) { foes.Add(f); f.Post = transform.position; if (kind == "trial") { f.Sworn = true; f.Rouse(); } } return f; }
        public static string Trait(string id) => GameData.Traits[Mathf.Abs(id.GetHashCode() % 997 + (int)(Game.I.State.age / 40)) % GameData.Traits.Length];
        void Fill()
        {
            int t = T; foes.Clear(); float tough = t == 0 ? 2.8f : 3.8f; if (kind == "nest") { var n = GameData.Nest(t); var e = GameData.Champion(GameData.Fit(n.mother, t), null, n.name, tough * 1.5f); e.rooted = true; e.style = n.mother == "spider" || n.mother == "scorpion" || n.mother == "leech" || n.mother == "icegolem" || e.style == "leap" || e.style == "burrow" || e.style == "blink" || e.style == "orbit" || e.style == "thief" ? "lob" : e.style;   // a mother stays on her nest
            if (e.shot == default) e.shot = new Color(.8f, .9f, .6f); e.height = Mathf.Min(3.3f, e.height * 1.25f); if (n.mother == "blackback") { e.height = 1.7f; e.tint = Color.white; } /* wings and all, and as black and white as she was drawn */ var m = Put(e, transform.position); if (m) m.brood = n.young; return; }
            var who = kind == "camp" ? GameData.Camp(t)[squad % GameData.Camp(t).Length] : GameData.Wilds(t)[Random.Range(0, GameData.Wilds(t).Length)].Take(3).ToArray(); if (kind == "rescue" && who.Length == 1 && t < 5) who = who.Concat(who).ToArray();
            for (int i = 0; i < who.Length; i++) { var e = GameData.Fit(who[i], t); if (i == 0 && kind == "camp") e = GameData.Champion(e, Trait(id), null, tough); Put(e, transform.position + Quaternion.Euler(0, i * 360f / who.Length + 40, 0) * Vector3.forward * (kind == "rescue" ? 3 : 3.4f)); }
        }
        protected override void Update()
        {
            base.Update(); if (!Game.I || Combat.Paused || Combat.I.Boss) return; if (trial) { Ring(); return; } if (soul && at == At.Live && Random.value < Time.deltaTime * .35f && Far < 26) CombatHud.Say(soul.transform.position + Vector3.up * .8f, Cries[Random.Range(0, Cries.Length)], new Color(1, .8f, .6f));
            if ((next -= Time.deltaTime) > 0) return; next = .3f; float d = Far; if (kind == "trial") { if (flame && flame.enabled != trial) flame.enabled = trial; return; }
            if (at == At.Quiet && Fresh && d < 46) { at = At.Live; horn = false; Fill(); began = foes.Count; Show(); }
            else if (at == At.Live && d > 74) { foreach (var f in foes) if (f) Destroy(f.gameObject); foes.Clear(); at = At.Quiet; }
            else if (at == At.Live && Gone) { foreach (var f in foes) if (f) Destroy(f.gameObject); foes.Clear(); at = At.Quiet; next = 1; }   // sent away by a rest or a journey, not beaten
            else if (at == At.Live && kind == "camp" && T > 0 && !horn && Alive && began > 2 && foes.Count(f => f && f.Alive) <= began / 2 && foes.Any(f => f && f.Engaged)) { horn = true; UI.Toast("A horn! More of them are coming", "t_beasts"); Sound.Play("encounter", .6f); var more = GameData.Camp(T)[(squad + 1) % GameData.Camp(T).Length]; for (int i = 0; i < 2; i++) { var o = Quaternion.Euler(0, 150 + i * 60, 0) * Vector3.forward * 9; var f = Put(GameData.Fit(more[i % more.Length], T), transform.position + o); if (f) f.Rouse(); } }
            else if (at == At.Live && !Alive) { at = At.Won; Show(); if (kind == "nest") { S.Stamp(id); S.Count("nests", 1); at = At.Quiet; Prize(T, 2, "The nest is broken. Among the leavings:"); Show(); } else { S.SetFlag("won_" + id); Sound.Play("quest", .6f); UI.Toast(kind == "camp" ? "The camp is yours" : "The traveller is safe", kind == "camp" ? "gold" : "t_save"); } GameState.Notify(); }
            else if (at == At.Quiet && kind == "rescue" && !Fresh && d > 50) Show();
        }
        static readonly string[] Cries = { "Help! Over here!", "Get off the cart!", "Shoo! Shoo!", "Somebody!" };
        public override void Interact() => Game.I.Run(kind == "camp" ? Loot() : kind == "trial" ? Dare() : Thanks());
        IEnumerator Loot() { Face(Position); Sound.Play("open", .9f); S.flags.Remove("won_" + id); S.Stamp(id); S.Count("camps", 1); at = At.Quiet; Combat.Burst(Position + Vector3.up * .5f, UI.Gold, 24, 3, .2f); Prize(T, 2, "In the strongbox:"); Show(); yield break; }

        // ---------------------------------------------------------------- the traveller
        IEnumerator Thanks()
        {
            soul.Face(PlayerController.I.transform.position - soul.transform.position); Face(soul.transform.position); var face = SpriteBank.Face(soul.sheet); string who = "Traveller"; if (at == At.Won)
            {
                at = At.Quiet; S.flags.Remove("won_" + id); S.Stamp(id); S.Count("rescues", 1); yield return UI.Say(who, face, new[] { Said[Mathf.Abs(id.GetHashCode()) % Said.Length], "Take this. And if you need anything, the cart is open. Your prices, not my prices." }); Prize(T, 1, "The traveller gives you"); Show();
            }
            else yield return UI.Say(who, face, new[] { "Still here! The axle needs an hour yet. Have a look, have a look." });
            if (trader == null) trader = new NpcDef { id = "trader", name = who + "'s cart", sprite = soul.sheet, shop = Wares(T, (int)(S.age / 24) + id.Length) }; yield return Menus.Shop(trader);
        }
        static readonly string[] Said = { "I've driven this road for twenty years and never once been eaten. Today was very nearly the day.", "You came at them like weather. I have never been so glad of weather.", "They wanted the cheese. I would have died for the cheese. I see now that this was foolish." };
        public static string[] Wares(int tier, int seed)
        {
            var r = new System.Random(seed * 31 + 7); var fine = new[] { "sword", "staff", "bow", "mace", "armor" }; int g = tier <= 0 ? 2 : tier <= 3 ? 2 : tier == 5 || tier >= 8 ? 4 : 3; var l = new List<string> { "potion", "hipotion", "ether", tier >= 4 ? "tonic" : "stew", "c_pie", "c_skewer" }; if (tier >= 2) l.Add("c_chowder"); if (tier >= 4) l.Add("elixir"); l.Add(fine[r.Next(fine.Length)] + g); string c = "charm" + (1 + r.Next(tier >= 4 ? 8 : 4)); l.Add(c); return l.Distinct().ToArray();
        }

        // ---------------------------------------------------------------- the ring of stones
        public static bool TestDare;
        IEnumerator Dare()
        {
            Face(transform.position); int best = S.Tally("best_" + id); yield return UI.Say("The standing stone", null, new[] { "It is warm, and it hums. Three times the ring will fill. Leave it and the stone goes dark." + (best > 0 ? $"\nYour best: {(1000 - best / 10f):0.0} seconds." : "") });
            yield return UI.Choose(new[] { new Option("Accept the trial"), new Option("Leave it be") }, new Rect(1090, 620, 600, 130)); if (UI.Choice != 0) yield break; trial = true; wave = 0; clock = 0; away = 0; foes.Clear(); foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); Show(); Sound.Play("spell", .8f); CameraRig.Kick(.3f);
        }
        void Ring()
        {
            clock += Time.deltaTime; if (Far > 18) { if (away == 0) { UI.Toast("Get back inside the ring!", "t_beasts"); Sound.Play("cancel", .4f); } away += Time.deltaTime; if (away > 6 || Far > 40) { foreach (var f in foes) if (f) f.Fade(); foes.Clear(); trial = false; Show(); UI.Toast("The stone goes dark"); Sound.Play("cancel", .6f); return; } } else away = 0; if (Random.value < Time.deltaTime * 9) { var o = Random.insideUnitCircle.normalized * 9; Sparks.Emit(transform.position + new Vector3(o.x, .3f, o.y), new Color(.75f, .6f, 1), 1, 1.4f, .22f, 1.2f); }
            if (Alive) return; int t = T; if (wave == 3)
            {
                trial = false; S.Stamp(id); S.Count("trials", 1); int v = Mathf.Max(1, Mathf.RoundToInt((1000 - clock) * 10)); bool record = v > S.Tally("best_" + id); S.Best("best_" + id, v); Show(); Sound.Play("levelup", .8f); Fx.Play("pillar", PlayerController.I.transform.position, 1.3f, new Color(.8f, .7f, 1), 0, false, false, 14); UI.Toast($"Trial passed in {clock:0} seconds{(record ? ", your best yet" : "")}", "t_save"); Prize(t, clock < 60 ? 2 : 1, "The stone gives up"); int xp = 40 + t * 60; foreach (var m in S.party) m.GainXp(xp); GameState.Notify(); return;
            }
            wave++; UI.Toast($"{(wave == 1 ? "First" : wave == 2 ? "Second" : "Last")} wave", "t_beasts"); Sound.Play("encounter", .5f); var g = GameData.Wilds(t); var who = g[Random.Range(0, g.Length)].ToList(); if (wave > 1 && (t < 5 || who.Count < 3)) who.AddRange(g[Random.Range(0, g.Length)].Take(t == 0 ? 1 : 2)); for (int i = 0; i < who.Count; i++) { var e = GameData.Fit(who[i], t); if (wave == 3 && i == 0) e = GameData.Champion(e, GameData.Traits[Random.Range(0, 6)], null, t == 0 ? 1.8f : 2.4f); var f = Put(e, transform.position + Quaternion.Euler(0, i * 360f / who.Count + wave * 50, 0) * Vector3.forward * 6.5f, false); if (!f) continue; f.Rouse(); Fx.Play("darkburst", f.transform.position + Vector3.up * .6f, 1.1f, new Color(.8f, .7f, 1), 0, false, false, 16); }
        }
        public bool Testing => trial; public int State => (int)at; public IEnumerable<FieldEnemy> Guards => foes.Where(f => f);
    }
}
