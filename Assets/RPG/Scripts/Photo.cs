using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;

namespace RPG
{
    /// The world holds its breath and the camera is yours. Pictures are kept in a folder of their own beside the saved game.
    public static class Photo
    {
        public static string Folder => Application.isEditor ? Path.Combine(Application.dataPath, "..", "Logs", "Pictures") : Path.Combine(Application.persistentDataPath, "Pictures"); public static string Last; public static bool On;
        /// Set by tests: moves the view, then takes the picture.
        public static Vector3 TestMove; public static bool TestShoot;
        public static IEnumerator Open()
        {
            if (!CameraRig.I || !PlayerController.I) yield break; On = true; var rig = CameraRig.I; var at = PlayerController.I.transform.position; float yaw = 0, pitch = rig.pitch, dist = rig.Reach * .8f, hour = DayNight.Hour, high = 0, idle = 0; bool turned = false; float home = rig.yaw; bool inside = !Game.I.Zone.outdoors; UI.ClearToasts();
            var pg = UI.Page("Photo"); var g = pg.gameObject.AddComponent<CanvasGroup>(); var bar = UI.Glass(pg, new Rect(330, 956, 1260, 76)); var keys = UI.Label(bar, UI.K("WASD  Look        Scroll  Nearer        Q R  Hour        F C  Height        Enter  Take it        Esc  Leave", "Stick  Look        Y X  Nearer        LB RB  Hour        A  Take it        B  Leave"), 25, new Rect(20, 20, 1220, 40), TextAlignmentOptions.Center); keys.enableAutoSizing = true; keys.fontSizeMin = 16; keys.fontSizeMax = 26; keys.enableWordWrapping = false; Sound.Play("open", .5f); yield return null;
            while (pg)
            {
                float dt = Time.unscaledDeltaTime; var v = new Vector2(Pads.Axis("Horizontal"), Pads.Axis("Vertical")) + (Vector2)TestMove; if (v.sqrMagnitude > 1) v.Normalize(); yaw = Mathf.Clamp(yaw - v.x * 38 * dt, -34, 34); pitch = Mathf.Clamp(pitch + v.y * 26 * dt, inside ? 14 : 4, 62); float z = Input.mouseScrollDelta.y * 1.2f + ((Pads.Held(KeyCode.JoystickButton3) ? 1 : 0) - (Pads.Held(KeyCode.JoystickButton2) ? 1 : 0)) * 14 * dt + TestMove.z; dist = Mathf.Clamp(dist - z, 5, inside ? rig.Reach : 34);
                float h = (Input.GetKey(KeyCode.R) || Pads.Held(KeyCode.JoystickButton5) ? 1 : 0) - (Input.GetKey(KeyCode.Q) || Pads.Held(KeyCode.JoystickButton4) ? 1 : 0), up = (Input.GetKey(KeyCode.F) ? 1 : 0) - (Input.GetKey(KeyCode.C) ? 1 : 0); high = Mathf.Clamp(high + up * 3 * dt, -.6f, 5); if (h != 0) { hour = Mathf.Repeat(hour + h * 3.2f * dt, 24); turned = true; } if (turned) DayNight.Force = hour; rig.Script = (at + Vector3.up * high, home + yaw, pitch, dist);
                idle = v.sqrMagnitude > .01f || z != 0 || h != 0 || up != 0 ? 0 : idle + dt; g.alpha = Mathf.MoveTowards(g.alpha, idle > 4 || idle < .2f && Time.frameCount > 0 && v.sqrMagnitude > .01f ? .12f : 1, dt * 2.5f); if (UI.Cancel || Keys.Down(Act.Photo)) break; if (UI.Confirm || Input.GetMouseButtonDown(0) || TestShoot) { TestShoot = false; yield return Shoot(pg); idle = 0; } yield return null;
            }
            rig.Script = null; DayNight.Force = null; On = false; Sound.Play("cancel", .6f); rig.Snap(); if (pg) Object.Destroy(pg.gameObject);
        }
        static IEnumerator Shoot(RectTransform pg)
        {
            string say; try
            {
                var cam = Camera.main; int w = Mathf.Clamp(Screen.width, 1280, 3840), h = Mathf.Clamp(Screen.height, 720, 2400); var rt = RenderTexture.GetTemporary(w, h, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = was; RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt);
                Directory.CreateDirectory(Folder); Last = Path.Combine(Folder, $"Halewick {System.DateTime.Now:yyyy-MM-dd HH.mm.ss}.png"); File.WriteAllBytes(Last, t.EncodeToPNG()); Object.Destroy(t); say = "Picture kept in the folder Pictures, beside your saved game"; Game.I.State.Count("pictures", 1);
            }
            catch (System.Exception e) { Debug.LogWarning("Picture failed: " + e.Message); say = "The picture could not be saved"; }
            Sound.Play("confirm", .8f); var flash = UI.Block(pg, new Rect(-700, -400, 3320, 1900), Color.white); var note = UI.Label(pg, say, 27, new Rect(360, 900, 1200, 44), TextAlignmentOptions.Center); UI.Shadow(note); for (float e = 0; e < 1.6f && pg; e += Time.unscaledDeltaTime) { flash.color = new Color(1, 1, 1, Mathf.Clamp01(.8f - e * 2.4f)); note.alpha = Mathf.Clamp01((1.6f - e) * 2); if (e > .5f && UI.Cancel) break; yield return null; } if (flash) Object.Destroy(flash.gameObject); if (note) Object.Destroy(note.gameObject);
        }
    }
}
