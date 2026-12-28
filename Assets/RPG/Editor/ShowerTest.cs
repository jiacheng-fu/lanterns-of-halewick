using System.Collections;
using System.Linq;
using UnityEngine;
using RPG;

public static partial class PlayTest
{
    public static void Showers() => Begin("showers");
    /// Rain in every green land by day and by night, thicker snow in the mountains, none in the desert, a soft sound of it indoors. And the plan of the sky: how often, how long, and never in the first hours.
    static IEnumerator ShowersSteps()
    {
        yield return Ready(); var g = Game.I; string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); bool Want(string s) => string.IsNullOrEmpty(only) || only.Split(',').Contains(s); Team(12, 3, "rowan", "lyra");
        foreach (var land in new[] { "game", "Greenhollow", "Whisperwood", "Saltcove", "LongStrand", "Tanglewood", "Hollin", "Frostpeak", "Fenmere", "Suncleft", "RedStair" })
        {
            int n = 0, wet = 0, spells = 0; bool was = false; for (float a = 0; a < 2400; a += .1f) { bool w = Shower.Plan(land, a) > .25f; n++; if (w) wet++; if (w && !was) spells++; was = w; } bool dry = land == "Suncleft" || land == "RedStair"; float share = wet / (float)n; Check(dry ? wet == 0 : share > .06f && share < .4f, $"{land}: rain {share:0%} of the time, {spells} showers in 100 days"); float first = 0; while (first < 400 && Shower.Plan(land, first) <= 0) first += .1f; Check(dry || first >= 14, $"{land}: the first after {first:0} hours");
        }
        foreach (var (scene, spawn) in new[] { ("game", (string)null), ("Greenhollow", "TownRoad"), ("Whisperwood", "TownSpawn"), ("Saltcove", "Pier"), ("Frostpeak", "ValleyRoad"), ("Fenmere", "WoodRoad"), ("Suncleft", "PassRoad") })
        {
            if (!Want(scene)) continue; Shower.Force = null; yield return Go(scene, spawn); foreach (var e in Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; bool green = scene != "Suncleft", snow = scene == "Frostpeak"; var c = g.GetComponentInChildren<Canvas>();
            foreach (float h in new[] { 12f, 22f })
            {
                g.State.hour = h; Shower.Force = 0; yield return Until(() => Shower.Soaked == 0 && Shower.Wet == 0, 9); c.enabled = false; Snap($"wet_{scene}_{h:00}_a.jpg"); Check(h > 20 || Shower.Soaked < .01f, $"{scene} at {h}: dry before the rain"); float sun = DayNight.I.sun.intensity; Shower.Force = 1; yield return Wait(16); Snap($"wet_{scene}_{h:00}_b.jpg"); c.enabled = true;
                Check(green == Shower.Wet > .9f, $"{scene} at {h}: wet {Shower.Wet:0.0}"); Check(Shower.Soaked > .9f == (green && !snow), $"{scene} at {h}: the ground is soaked {Shower.Soaked:0.0}"); Check(green == DayNight.I.sun.intensity < sun * .95f, $"{scene} at {h}: the sun goes from {sun:0.00} to {DayNight.I.sun.intensity:0.00}");
                int Count(string n) => Object.FindObjectsOfType<ParticleSystem>().Where(p => p.name == n).Sum(p => p.particleCount); int drops = Count("Rain"), rings = Count("Splashes"); Check(green && !snow ? drops > 120 && rings > 8 : drops == 0, $"{scene} at {h}: {drops} drops, {rings} splashes");
            }
            Shower.Force = 0; yield return Until(() => Shower.Wet == 0, 20); yield return Wait(1.5f); Check(Shower.Wet == 0 && Object.FindObjectsOfType<ParticleSystem>().Where(p => p.name == "Rain").Sum(p => p.particleCount) == 0, scene + ": it stops again");
        }
        Shower.Force = null;
    }
}
