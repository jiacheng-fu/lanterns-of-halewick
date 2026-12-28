using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RPG
{
    /// Controller buttons carry different numbers on Windows, Linux and Mac. The game always asks with the Windows numbers (A 0, B 1, X 2, Y 3, LB 4, RB 5, Back 6, Start 7, sticks 8 and 9) and this finds the right ones.
    public static class Pads
    {
        static readonly bool mac = Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor, linux = Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.LinuxEditor;
        // Mac knows two layouts: the old one of the wired pad driver, which starts at 16, and the one of a pad on Bluetooth. Whichever was used last counts.
        static readonly int[] Linux = { 0, 1, 2, 3, 4, 5, 6, 7, 9, 10 }, Wired = { 16, 17, 18, 19, 13, 14, 10, 9, 11, 12 }, Wireless = { 0, 1, 3, 4, 6, 7, 10, 11, 13, 14 };
        // PlayStation pads, when nothing such as Steam makes them look like the usual kind
        static readonly int[] Sony = { 1, 2, 0, 3, 4, 5, 8, 9, 10, 11 }, SonyLinux = { 0, 1, 3, 2, 4, 5, 8, 9, 11, 12 };
        static bool wired; static int seen = -1; static float asked = -99; static bool sony;
        static void Look() { if (seen == Time.frameCount) return; seen = Time.frameCount; for (int i = 16; i < 20; i++) if (Input.GetKey(KeyCode.JoystickButton0 + i)) wired = true; for (int i = 0; i < 5; i++) if (Input.GetKey(KeyCode.JoystickButton0 + i)) wired = false; }
        public static bool IsSony(string name) { string n = (name ?? "").ToLowerInvariant(); return n == "wireless controller" || n.Contains("sony") || n.Contains("playstation") || n.Contains("dualsense") || n.Contains("dualshock") || n.Contains("ps4") || n.Contains("ps5"); }
        static bool Plain { get { if (Time.unscaledTime - asked > 2) { asked = Time.unscaledTime; sony = false; foreach (var n in Input.GetJoystickNames()) if (!string.IsNullOrEmpty(n)) { sony = IsSony(n); break; } } return sony; } }
        public static KeyCode Key(KeyCode k)
        {
            int i = k - KeyCode.JoystickButton0; if (i < 0 || i > 9) return k; if (Plain) return KeyCode.JoystickButton0 + (linux ? SonyLinux : Sony)[i]; if (!mac && !linux) return k; if (linux) return KeyCode.JoystickButton0 + Linux[i]; Look(); return KeyCode.JoystickButton0 + (wired ? Wired : Wireless)[i];
        }
        public static bool Down(KeyCode k) => Input.GetKeyDown(Key(k)); public static bool Held(KeyCode k) => Input.GetKey(Key(k));

        // ---------------------------------------------------------------- what is written on the buttons
        static readonly (string xbox, string sony)[] names = { ("LB", "L1"), ("RB", "R1"), ("A", "Cross"), ("B", "Circle"), ("X", "Square"), ("Y", "Triangle"), ("Start", "Options"), ("Back", "Share") };
        /// A hint written for the usual pad, in the words of the one in the player's hands.
        public static string Words(string s)
        {
            int want = Comfort.Buttons.Value; if (want == 1 || want == 0 && !Plain || string.IsNullOrEmpty(s)) return s; var w = s.Split(' '); for (int i = 0; i < w.Length; i++) { if (i > 1 && w[i - 1] == "" && w[i - 2] != "") continue; /* two blanks: this is what the button does, not the button */ string bare = w[i].TrimEnd(','); foreach (var (x, y) in names) if (bare == x && !(x == "A" && i > 0 && w[i - 1].Length > 0 && char.IsLower(w[i - 1][0]) && i + 1 < w.Length && w[i + 1].Length > 0)) { w[i] = y + w[i].Substring(bare.Length); break; } } return string.Join(" ", w);
        }

        // ---------------------------------------------------------------- the cross of buttons and the motors, where the system lets us at them
        [StructLayout(LayoutKind.Sequential)] struct State { public uint packet; public ushort buttons; public byte lt, rt; public short lx, ly, rx, ry; }
        [StructLayout(LayoutKind.Sequential)] struct Motors { public ushort low, high; }
        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")] static extern uint Ask(uint pad, out State s);
        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputSetState")] static extern uint Drive(uint pad, ref Motors m);
        static bool broken, crossless; static int read = -1, port = -1, was, cross; static float search, still; static Motors sent;
        static bool Windows => !mac && !linux && !broken && !Application.isBatchMode;
        /// Set by tests: 1 up, 2 down, 4 left, 8 right.
        public static int TestCross;
        static void Read()
        {
            if (read == Time.frameCount) return; read = Time.frameCount; was = cross; cross = TestCross; if (linux && !crossless) try { float x = Input.GetAxisRaw("Cross X"), y = Input.GetAxisRaw("Cross Y"); cross |= (y > .5f ? 1 : y < -.5f ? 2 : 0) | (x < -.5f ? 4 : x > .5f ? 8 : 0); if (cross != 0) UI.Pad = true; } catch (ArgumentException) { crossless = true; }   // a project without these two axes just has no cross
            if (mac && wired) for (int i = 0; i < 4; i++) if (Input.GetKey(KeyCode.JoystickButton5 + i)) cross |= 1 << i; if (!Windows) return;
            try
            {
                if (port < 0) { if (Time.unscaledTime < search) return; search = Time.unscaledTime + 2; for (uint i = 0; i < 4 && port < 0; i++) if (Ask(i, out _) == 0) port = (int)i; if (port < 0) return; }   // looking for a pad that is not there is slow, so only now and then
                if (Ask((uint)port, out var s) == 0) { cross |= s.buttons & 15; if (cross != 0) UI.Pad = true; } else port = -1;
            }
            catch (Exception) { broken = true; }
        }
        public static bool Cross(int b) { Read(); return (cross & b) != 0; } public static bool CrossDown(int b) { Read(); return (cross & b) != 0 && (was & b) == 0; }
        /// A stick, the keys or the cross of buttons, for menus.
        public static float Axis(string a) { float v = Input.GetAxisRaw(a); if (Mathf.Abs(v) > .3f) return v; return a == "Vertical" ? (Cross(1) ? 1 : Cross(2) ? -1 : v) : Cross(8) ? 1 : Cross(4) ? -1 : v; }
        /// Shakes the pad for a moment. Nothing happens on a system that has no simple way to do it.
        public static float Rumbled; public static void Rumble(float strength, float time)
        {
            if (Comfort.Rumble.Value == 0 || strength <= 0) return; strength *= Comfort.Rumble.Value == 1 ? .5f : 1; Rumbled = strength; if (!UI.Pad || !Windows || port < 0) return; still = Mathf.Max(still, Time.unscaledTime + time); Send((ushort)(Mathf.Clamp01(strength) * 60000), (ushort)(Mathf.Clamp01(strength * .7f) * 50000));
        }
        static void Send(ushort low, ushort high) { if (port < 0 || sent.low == low && sent.high == high) return; sent = new Motors { low = low, high = high }; try { Drive((uint)port, ref sent); } catch (Exception) { broken = true; } }
        public static void Tick() { Read(); if ((sent.low | sent.high) != 0 && Time.unscaledTime > still) Send(0, 0); }
        public static void Quiet() { still = 0; Send(0, 0); }
    }
}
