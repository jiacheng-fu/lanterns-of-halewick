using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A street musician. A coin buys a tune, and a good tune lifts the party for a while.
    public class Busker : Attraction
    {
        public CharacterSprite sprite; float note; static readonly (string name, string track)[] Tunes = { ("The Road to Greenhollow", "farm"), ("Salt on the Rail", "coast"), ("Snow over Hollin Pass", "snow"), ("The Caravan Bells", "desert"), ("Reeds at Evening", "fen"), ("The Inn Is Full", "inn") };
        public override string Prompt => "Listen to the music"; public override void Interact() => Game.I.Run(Listen());
        protected override void Update() { base.Update(); if (!Game.I || Game.I.Busy || Far > 24) return; if ((note -= Time.deltaTime) > 0) return; note = Random.Range(.5f, 1.1f); CombatHud.Say(sprite.transform.position + Vector3.up * .9f + Vector3.right * Random.Range(-.5f, .5f), Random.value < .5f ? "~" : "*", new Color(1, .9f, .6f), .9f); sprite.Shape = new Vector2(1, Random.Range(.96f, 1.04f)); }
        IEnumerator Listen()
        {
            sprite.Face(PlayerController.I.transform.position - transform.position); Face(transform.position); var o = Tunes.Select(t => new Option(t.name, "5", S.gold >= 5)).Concat(new[] { new Option("Just listen") }).ToList(); yield return UI.Choose(o, new Rect(1050, 420, 660, 470), true, null, "A tune for a coin?"); int c = UI.Choice; if (c < 0 || c >= Tunes.Length) yield break; S.gold -= 5; Sound.Play("coin", .7f); if (Game.I.Zone) Game.I.Zone.track = Tunes[c].track; var p = Place.At(transform.position); if (p) p.track = Tunes[c].track;
            S.Bless(c % 2 == 0 ? "vigour" : "haste", "song", 180); foreach (var m in S.party) m.sp = Mathf.Min(m.MaxSp, m.sp + m.MaxSp / 4); UI.Toast($"{Tunes[c].name}. {GameData.Boon(c % 2 == 0 ? "vigour" : "haste").line}", "s_rally"); Combat.Burst(transform.position + Vector3.up, UI.Gold, 14, 2, .16f); GameState.Notify();
        }
    }
}
