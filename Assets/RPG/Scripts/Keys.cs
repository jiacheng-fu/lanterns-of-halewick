using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    public enum Act { Attack, Dodge, Use, Skill1, Skill2, Skill3, Skill4, Art, Heal, Run, Next, Guide, Map, Menu, Photo, Bait }

    /// The keys of the keyboard, which the player may change. Every new key is stored with the settings, not with the game.
    public static class Keys
    {
        public class Bind { public Act act; public string name; public KeyCode normal; public string pad; KeyCode? now; string label; public string Label => label ?? (label = Keys.Name(Key)); public KeyCode Key { get => now ?? (now = (KeyCode)PlayerPrefs.GetInt("rpg.key." + act, (int)normal)).Value; set { now = value; label = null; Version++; PlayerPrefs.SetInt("rpg.key." + act, (int)value); } } public void Forget() { now = null; label = null; Version++; PlayerPrefs.DeleteKey("rpg.key." + act); } }
        static Bind B(Act a, string name, KeyCode k, string pad) => new Bind { act = a, name = name, normal = k, pad = pad };
        public static readonly Bind[] All =
        {
            B(Act.Run, "Run", KeyCode.LeftShift, "RB"), B(Act.Attack, "Attack", KeyCode.J, "X, hold for a heavy blow"), B(Act.Dodge, "Dodge roll", KeyCode.Space, "B"), B(Act.Skill1, "First skill", KeyCode.Q, "LB and X"), B(Act.Skill2, "Second skill", KeyCode.R, "LB and Y"), B(Act.Skill3, "Third skill", KeyCode.F, "LB and B"), B(Act.Skill4, "Fourth skill", KeyCode.C, "LB and A"),
            B(Act.Art, "Path ability", KeyCode.V, "LB and R3"), B(Act.Heal, "Healing item", KeyCode.H, "LB and RB"), B(Act.Bait, "Throw honey", KeyCode.B, "LB and Back"), B(Act.Use, "Talk, open, enter", KeyCode.E, "A"), B(Act.Next, "Choose another thing", KeyCode.T, "Y"), B(Act.Guide, "Show the way", KeyCode.G, "L3"), B(Act.Map, "Map", KeyCode.M, "Back"), B(Act.Photo, "Take a picture", KeyCode.P, "LB and L3"), B(Act.Menu, "Menu", KeyCode.Tab, "Start")
        };
        /// An action that is newer than the player's own keys moves out of their way.
        public static void Mend() { var me = Of(Act.Bait); if (!PlayerPrefs.HasKey("rpg.key.Bait") && System.Array.Exists(All, o => o != me && o.Key == me.Key)) foreach (var o in All) if (!System.Array.Exists(All, x => x.Key == o.normal)) { me.Key = o.normal; return; } }
        static Bind Of(Act a) { foreach (var b in All) if (b.act == a) return b; return null; }
        public static KeyCode Key(Act a) => Of(a).Key;
        public static bool Down(Act a) => Input.GetKeyDown(Of(a).Key); public static bool Held(Act a) => Input.GetKey(Of(a).Key);
        /// The name of a key as it stands on a keyboard.
        public static string Name(KeyCode k)
        {
            string s = k.ToString(); if (k >= KeyCode.Alpha0 && k <= KeyCode.Alpha9) return s.Substring(5); if (k >= KeyCode.Keypad0 && k <= KeyCode.Keypad9) return "Num " + s.Substring(6);
            switch (k) { case KeyCode.LeftShift: case KeyCode.RightShift: return "Shift"; case KeyCode.LeftControl: case KeyCode.RightControl: return "Ctrl"; case KeyCode.LeftAlt: case KeyCode.RightAlt: case KeyCode.AltGr: return "Alt"; case KeyCode.Mouse2: return "Wheel"; case KeyCode.Mouse3: return "Mouse 4"; case KeyCode.Mouse4: return "Mouse 5"; case KeyCode.CapsLock: return "Caps"; case KeyCode.BackQuote: return "`"; case KeyCode.Comma: return ","; case KeyCode.Period: return "."; case KeyCode.Slash: return "/"; case KeyCode.Semicolon: return ";"; case KeyCode.Quote: return "'"; case KeyCode.LeftBracket: return "["; case KeyCode.RightBracket: return "]"; case KeyCode.Minus: return "-"; case KeyCode.Equals: return "="; case KeyCode.Backslash: return "\\"; default: return s; }
        }
        public static string Name(Act a) => Of(a).Label; public static int Version;
        /// Turns a key as the texts call it into the one the player has chosen.
        public static string Now(string label) { foreach (var b in All) if (b.Key != b.normal && b.act != Act.Attack && Name(b.normal) == label) return Name(b.Key); return label; }
        /// Whether a key may be given away at all: moving, leaving and changing heroes stay where they are.
        public static bool Fixed(KeyCode k) => k == KeyCode.None || k == KeyCode.Escape || k == KeyCode.Mouse0 || k == KeyCode.Mouse1 || k == KeyCode.Return || k == KeyCode.W || k == KeyCode.A || k == KeyCode.S || k == KeyCode.D || k >= KeyCode.UpArrow && k <= KeyCode.LeftArrow || k >= KeyCode.Alpha1 && k <= KeyCode.Alpha4 || k >= KeyCode.JoystickButton0;
        /// Gives an action a new key. If another action had it, the two change places, so nothing is ever left without one.
        public static Bind Give(Act a, KeyCode k)
        {
            var me = Of(a); if (Fixed(k) || k == me.Key) return null; var other = All.FirstOrDefault(b => b != me && b.Key == k); if (other != null) other.Key = me.Key; me.Key = k; PlayerPrefs.Save(); return other;
        }
        public static void Reset() { foreach (var b in All) b.Forget(); PlayerPrefs.Save(); }
        public static bool Changed => All.Any(b => b.Key != b.normal);
        static KeyCode[] codes; /// The key that went down in this frame.
        public static KeyCode Any() { if (!Input.anyKeyDown) return KeyCode.None; foreach (var k in codes ?? (codes = (KeyCode[])Enum.GetValues(typeof(KeyCode)))) if (Input.GetKeyDown(k)) return k; return KeyCode.None; }
    }
}
