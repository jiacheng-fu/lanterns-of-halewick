using UnityEngine;

namespace RPG
{
    /// Options that make the game easier to read, to feel or to hold. They stand on the settings page with the rest.
    public static class Comfort
    {
        static System.Func<int, string> Names(params string[] n) => v => n[Mathf.Clamp(v, 0, n.Length - 1)];
        static Settings.Entry E(string key, string name, string help, int max, int normal, params string[] n) => new Settings.Entry { key = key, name = name, help = help, min = 0, max = max, normal = normal, show = Names(n) };
        public static readonly Settings.Entry Words = E("words", "Size of speech", "How large people's words are written.", 2, 0, "Normal", "Large", "Very large"),
            Warning = E("warning", "Danger on the ground", "The colour of the shapes that show where a blow will land. Choose the one you see best.", 3, 0, "Red", "Yellow", "Blue", "White"),
            Edges = E("edges", "Help at the edges", "In a fight, small arrows show foes outside the picture, and the edge of the screen glows when your health is low.", 1, 1, "Off", "On"),
            Rumble = E("rumble", "Rumble", "Shakes the controller when a blow lands.", 2, 1, "Off", "Soft", "Strong"),
            Buttons = E("buttons", "Button names", "What the controller hints call the buttons. Automatic looks at the controller that is plugged in.", 2, 0, "Automatic", "A B X Y", "Cross, Circle"),
            Skip = E("skip", "Skipping a scene", "Hold the key for a moment, or tap it once.", 1, 0, "Hold", "Tap"),
            Feed = E("feed", "Things you find", "Shows what you pick up at the side of the screen.", 1, 1, "Off", "On");
        public static readonly Settings.Entry[] Rows = { Words, Warning, Edges, Rumble, Buttons, Skip, Feed, Armoury.Holding };
        public static float Speech => new[] { 1, 1.16f, 1.32f }[Words.Value];
        static readonly Color[] rim = { new Color(1, .25f, .15f), new Color(1, .86f, .1f), new Color(.2f, .55f, 1), new Color(1, 1, 1) }, body = { new Color(1, .45f, .2f), new Color(1, .95f, .35f), new Color(.45f, .8f, 1), new Color(1, 1, .92f) };
        /// How texts call the shapes on the ground.
        public static string Shapes => new[] { "Red", "Yellow", "Blue", "White" }[Warning.Value] + " shapes";
        public static Color Danger(bool fill, float a) { var c = (fill ? body : rim)[Warning.Value]; c.a = a; return c; }
    }
}
