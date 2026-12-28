using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Party panel, skill bar, enemy bars, boss bar and floating numbers.
    public class CombatHud : MonoBehaviour
    {
        class Card { public RectTransform r; public Image frame, face, hp, sp; public TMP_Text name, nums, key; public string id; }
        class Slot { public Image icon, cool, glint; public float left; public TMP_Text key, cost, name; public RectTransform r; }
        class Tag { public RectTransform r; public Image bar; public TMP_Text shield, name; public Image[] weak; public CanvasGroup g; }
        class Pop { public TMP_Text t; public Vector3 at; public float age, life, size; public Vector2 drift; }
        static CombatHud I; RectTransform root, world; readonly List<Card> cards = new List<Card>(); readonly List<Slot> slots = new List<Slot>(); readonly List<Tag> tags = new List<Tag>(); readonly List<Pop> pops = new List<Pop>(); readonly Stack<TMP_Text> pool = new Stack<TMP_Text>();
        RectTransform boss, bar; TMP_Text bossName, bossShield, buffs, potion; Image bossBar, bossLag; Image[] bossWeak; float lag = 1; static readonly Act[] acts = { Act.Skill1, Act.Skill2, Act.Skill3, Act.Skill4, Act.Heal, Act.Art }; static readonly string[] pad = { "LB X", "LB Y", "LB B", "LB A", "LB RB", "LB R3" }; bool wasPad; int labels = -1;

        void Start()
        {
            I = this; world = UI.Node("World labels", UI.Root.parent); UI.Stretch(world); world.SetSiblingIndex(0); root = UI.Node("Combat", UI.Hud); UI.Stretch(root); root.SetSiblingIndex(0); var people = Calm.Layer(Calm.Part.Party, root); var moves = Calm.Layer(Calm.Part.Skills, root);
            for (int i = 0; i < 4; i++)
            {
                var p = UI.Glass(people, new Rect(0, 0, 330, 92)); var r = (RectTransform)p.parent; r.anchorMin = r.anchorMax = r.pivot = Vector2.zero; var c = new Card { r = r, frame = r.GetComponent<Image>() }; c.face = UI.Picture(p, null, new Rect(10, 8, 72, 76)); c.name = UI.Label(p, "", 22, new Rect(92, 9, 160, 30), TextAlignmentOptions.TopLeft, UI.Gold); c.nums = UI.Label(p, "", 19, new Rect(150, 12, 164, 28), TextAlignmentOptions.TopRight); c.hp = UI.Bar(p, new Rect(92, 42, 222, 16), 1, new Color(.42f, .82f, .42f)); c.sp = UI.Bar(p, new Rect(92, 63, 222, 12), 1, new Color(.4f, .62f, .97f)); c.key = UI.Label(p, (i + 1).ToString(), 19, new Rect(12, 62, 30, 26), TextAlignmentOptions.TopLeft, UI.Gold); UI.Shadow(c.key); cards.Add(c);
            }
            bar = UI.Node("Skills", moves); bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(1, 0); bar.anchoredPosition = new Vector2(-28, 24); bar.sizeDelta = new Vector2(560, 116);
            for (int i = 0; i < 6; i++)
            {
                var p = UI.Glass(bar, new Rect(i * 112, 0, 100, 100)); var s = new Slot { r = (RectTransform)p.parent, glint = UI.Block(p, new Rect(-22, -22, 144, 144), new Color(1, .82f, .4f, 0), "glow"), icon = UI.Picture(p, null, new Rect(16, 14, 68, 68)) }; s.cool = UI.Block(p, new Rect(10, 10, 80, 80), new Color(0, 0, 0, .72f)); s.cool.sprite = UI.Skin("bar", 12); s.cool.type = Image.Type.Filled; s.cool.fillMethod = Image.FillMethod.Radial360; s.cool.fillOrigin = 2; s.key = UI.Label(p, Keys.Name(acts[i]), 23, new Rect(12, 6, 84, 30), TextAlignmentOptions.TopLeft, UI.Gold); s.cost = UI.Label(p, "", 20, new Rect(40, 70, 48, 26), TextAlignmentOptions.TopRight); UI.Shadow(s.key); UI.Shadow(s.cost); slots.Add(s);
            }
            buffs = UI.Label(moves, "", 23, new Rect(0, 0, 600, 34), TextAlignmentOptions.BottomRight, UI.Gold); var b = buffs.rectTransform; b.anchorMin = b.anchorMax = b.pivot = new Vector2(1, 0); b.anchoredPosition = new Vector2(-34, 136); UI.Shadow(buffs);
            boss = (RectTransform)UI.Glass(root, new Rect(0, 0, 900, 104)).parent; boss.anchorMin = boss.anchorMax = boss.pivot = new Vector2(.5f, 1); boss.anchoredPosition = new Vector2(0, -24); bossName = UI.Title(boss, "", 28, new Rect(34, 14, 560, 40)); bossShield = UI.Label(boss, "", 25, new Rect(560, 16, 120, 36), TextAlignmentOptions.TopRight, new Color(.65f, .85f, 1)); bossLag = UI.Bar(boss, new Rect(34, 60, 832, 24), 1, new Color(1, .85f, .6f)); bossBar = UI.Bar(boss, new Rect(34, 60, 832, 24), 1, new Color(.9f, .3f, .27f)); bossBar.transform.parent.parent.GetComponent<Image>().color = Color.clear; bossWeak = Enumerable.Range(0, 5).Select(i => UI.Picture(boss, null, new Rect(700 + i * 34, 16, 32, 32))).ToArray();
        }
        // ---------------------------------------------------------------- floating text
        public static void Number(Vector3 at, int n, Color c, float size = 1, string pre = "") => Add(at, pre + n, c, 40 * size, .75f, true);
        public static void Say(Vector3 at, string s, Color c, float size = 1) => Add(at + Vector3.up * .9f, s, c, 28 * size, 1.25f, false);
        static void Add(Vector3 at, string s, Color c, float size, float life, bool scatter)
        {
            if (!I || !I.world) return; if (I.pops.Count > 60) I.Free(0); var t = I.pool.Count > 0 ? I.pool.Pop() : null; if (!t) { t = UI.Label(I.world, "", 30, new Rect(0, 0, 600, 80), TextAlignmentOptions.Center); UI.Shadow(t); t.rectTransform.anchorMin = t.rectTransform.anchorMax = Vector2.zero; t.rectTransform.pivot = Vector2.one / 2; }
            t.gameObject.SetActive(true); t.text = s; t.color = c; t.fontSize = size; I.pops.Add(new Pop { t = t, at = at, life = life, size = size, drift = new Vector2(scatter ? Random.Range(-46f, 46f) : 0, scatter ? 80 : 44) });
        }
        void Free(int i) { var p = pops[i]; p.t.gameObject.SetActive(false); pool.Push(p.t); pops.RemoveAt(i); }
        bool Screen(Vector3 w, out Vector2 p) { var cam = Camera.main; p = default; if (!cam) return false; var v = cam.WorldToViewportPoint(w); p = new Vector2(v.x * world.rect.width, v.y * world.rect.height); return v.z > 0 && v.x > -.1f && v.x < 1.1f && v.y > -.1f && v.y < 1.15f; }

        void LateUpdate()
        {
            var g = Game.I; if (!g || !world) return; bool on = g.InWorld && !g.Busy && !g.InCutscene; if (world.gameObject.activeSelf != on) world.gameObject.SetActive(on); if (!g.InWorld) return;
            for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; p.age += Time.unscaledDeltaTime; if (p.age > p.life) { Free(i); continue; } float k = p.age / p.life; if (Screen(p.at, out var s)) p.t.rectTransform.anchoredPosition = s + p.drift * (1 - (1 - k) * (1 - k)); p.t.alpha = Mathf.Clamp01((1 - k) * 3); p.t.transform.localScale = Vector3.one * Mathf.Lerp(1.5f, 1, k * 6); }
            if (!on) return; var lead = PlayerController.I ? PlayerController.I.Hero : null; if (!lead || lead.M == null) return; var party = g.State.party; Edge.Tick(world, lead);
            for (int i = 0; i < 4; i++)
            {
                var c = cards[i]; bool have = i < party.Count; if (c.r.gameObject.activeSelf != have) c.r.gameObject.SetActive(have); if (!have) continue; var m = party[i]; bool cur = m.id == lead.id; c.r.anchoredPosition = new Vector2(28, 62 + (party.Count - 1 - i) * 96); c.r.localScale = Vector3.one * (cur ? 1 : .88f);
                if (c.id != m.id) { c.id = m.id; c.face.sprite = SpriteBank.Face(m.Def.sprite); c.face.enabled = c.face.sprite; } c.name.text = $"{m.Def.name} <size=17><color=#AAB>Lv {m.level}</color></size>"; c.nums.text = m.hp.ToString(); UI.SetBar(c.hp, (float)m.hp / m.MaxHp); UI.SetBar(c.sp, (float)m.sp / m.MaxSp); c.hp.color = m.hp < m.MaxHp * .3f ? new Color(.95f, .4f, .3f) : new Color(.42f, .82f, .42f); c.face.color = m.hp > 0 ? Color.white : new Color(.4f, .4f, .45f); c.frame.color = cur ? Color.white : new Color(.72f, .72f, .78f, .9f); c.key.enabled = party.Count > 1 && !UI.Pad;
            }
            int look = Keys.Version * 8 + Comfort.Buttons.Value; if (wasPad != UI.Pad || look != labels) { labels = look; wasPad = UI.Pad; for (int i = 0; i < 6; i++) { slots[i].key.text = UI.K(Keys.Name(acts[i]), pad[i]); slots[i].key.fontSize = UI.Pad ? 19 : 25; } }
            var sk = lead.M.Def.skills; int learnt = sk.Take(4).Count(k => GameData.Skills[k].level <= lead.M.level), put = 0; for (int i = 0; i < 4; i++) { var d = GameData.Skills[sk[i]]; var s = slots[i]; bool known = d.level <= lead.M.level; if (s.r.gameObject.activeSelf != known) s.r.gameObject.SetActive(known); if (!known) continue; s.r.anchoredPosition = new Vector2((4 - learnt + put++) * 112, 0); s.icon.sprite = UI.Icon("s_" + d.id); s.icon.enabled = s.icon.sprite; float cd = lead.Cooldown(d); s.cool.fillAmount = known ? cd / lead.M.Cooldown(d) : 1; Glint(s, cd); s.icon.color = known && lead.M.sp >= lead.M.Cost(d) ? Color.white : new Color(.5f, .5f, .6f); s.cost.text = known ? lead.M.Cost(d).ToString() : "Lv" + d.level; s.cost.color = lead.M.sp >= lead.M.Cost(d) ? new Color(.65f, .82f, 1) : new Color(1, .5f, .45f); }
            { var d = lead.M.Art; var s = slots[5]; if (s.r.gameObject.activeSelf != (d != null)) s.r.gameObject.SetActive(d != null); if (d != null) { s.r.anchoredPosition = new Vector2((3 - learnt) * 112, 0); s.icon.sprite = UI.Icon(d.icon); s.icon.enabled = s.icon.sprite; s.cool.fillAmount = lead.Cooldown(d) / lead.M.Cooldown(d); Glint(s, lead.Cooldown(d)); bool rich = lead.M.sp >= lead.M.Cost(d); s.icon.color = rich ? Color.white : new Color(.5f, .5f, .6f); s.cost.text = lead.M.Cost(d).ToString(); s.cost.color = rich ? new Color(.65f, .82f, 1) : new Color(1, .5f, .45f); } }
            string heal = PlayerController.QuickHeal(g.State); var h = slots[4]; h.icon.sprite = UI.Icon(heal ?? "potion"); h.icon.enabled = h.icon.sprite; h.icon.color = heal != null ? Color.white : new Color(.4f, .4f, .4f, .6f); h.cool.fillAmount = 0; h.cost.text = heal != null ? "x" + g.State.Count(heal) : "";
            buffs.text = (Combat.I.AttackUp > 0 ? "Attack up   " : "") + (Combat.I.DefenceUp > 0 ? "Defence up   " : "") + string.Join("   ", g.State.boons.Select(o => $"<color=#{ColorUtility.ToHtmlStringRGB(GameData.Boon(o.id).color)}>{GameData.Boon(o.id).name}</color> <size=19>{(int)o.left / 60}:{(int)o.left % 60:00}</size>"));
            var b = Combat.I.Boss; if (boss.gameObject.activeSelf != (bool)b) { boss.gameObject.SetActive(b); lag = 1; }
            if (b) { bossName.text = b.def.name; float v = (float)b.hp / b.maxHp; UI.SetBar(bossBar, v); lag = Mathf.MoveTowards(lag, v, Time.deltaTime * .25f); UI.SetBar(bossLag, Mathf.Max(lag, v)); bossShield.text = b.Broken ? "BREAK" : "Guard " + b.shield; Weak(bossWeak, b); }
            int n = 0; foreach (var f in Combat.Foes) { if (!f || !f.Alive || f.Boss || f.Hidden || !f.Engaged && !f.Straw && f.hp == f.maxHp || !Screen(f.transform.position + Vector3.up * (f.Tall + .35f), out var s)) continue; var t = n < tags.Count ? tags[n] : NewTag(); n++; if (!t.r.gameObject.activeSelf) t.r.gameObject.SetActive(true); t.r.anchoredPosition = s; if (t.name.enabled != f.def.champ) t.name.enabled = f.def.champ; if (f.def.champ && t.name.text != f.def.name) { t.name.text = f.def.name; t.name.color = f.def.trait == null ? UI.Gold : Color.Lerp(GameData.TraitColor(f.def.trait), Color.white, .25f); } UI.SetBar(t.bar, (float)f.hp / f.maxHp); t.shield.text = f.Broken ? "!" : f.shield.ToString(); t.shield.color = f.Broken ? UI.Gold : new Color(.7f, .88f, 1); Weak(t.weak, f); }
            for (int i = n; i < tags.Count; i++) if (tags[i].r.gameObject.activeSelf) tags[i].r.gameObject.SetActive(false);
        }
        /// A skill that is ready again catches the light for a moment.
        static void Glint(Slot s, float left) { var c = s.glint.color; if (s.left > .3f && left <= 0) c.a = .9f; if (left <= 0 || left > .3f) s.left = left; c.a = Mathf.MoveTowards(c.a, 0, Time.unscaledDeltaTime * 1.6f); s.glint.color = c; s.icon.transform.localScale = Vector3.one * (1 + c.a * .14f); }
        static void Weak(Image[] im, FieldEnemy f) { for (int i = 0; i < im.Length; i++) { bool has = i < f.def.weak.Length; im[i].enabled = has; if (!has) continue; bool known = f.known.Contains(f.def.weak[i]) || Game.I.State.Knows(f.def.id); im[i].sprite = UI.Icon("e_" + f.def.weak[i]); im[i].color = known ? Color.white : new Color(0, 0, 0, .75f); } }
        Tag NewTag() { var r = UI.Node("Foe", world); r.anchorMin = r.anchorMax = Vector2.zero; r.pivot = new Vector2(.5f, 0); r.sizeDelta = new Vector2(110, 40); var t = new Tag { r = r, bar = UI.Bar(r, new Rect(18, 28, 92, 10), 1, new Color(.9f, .35f, .3f)), shield = UI.Label(r, "", 21, new Rect(-4, 17, 22, 30), TextAlignmentOptions.Center) }; UI.Shadow(t.shield); t.name = UI.Label(r, "", 21, new Rect(-95, -18, 300, 30), TextAlignmentOptions.Center); UI.Shadow(t.name); t.weak = Enumerable.Range(0, 4).Select(i => UI.Picture(r, null, new Rect(18 + i * 23, 4, 22, 22))).ToArray(); tags.Add(t); return t; }
    }
}
