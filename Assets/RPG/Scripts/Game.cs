using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Persistent root: owns the save data, the UI, sound, scene travel and fights.
    public class Game : MonoBehaviour
    {
        public static Game I { get; private set; } public const string Title = "MainMenu", FirstScene = "game";
        public GameState State = new GameState(); public Zone Zone { get; private set; } int busy; string spawn; bool placed;
        public bool Fighting => Combat.I && Combat.I.Active; public bool Busy => busy > 0; public bool InWorld => Zone != null; public bool InCutscene;
        public string PlaceName { get { var p = PlayerController.I ? Place.At(PlayerController.I.transform.position) : null; return p ? p.title : Zone ? Zone.title : ""; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot() { if (I == null) { var g = new GameObject("RPG Game"); DontDestroyOnLoad(g); g.AddComponent<Game>(); } }
        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this; State = GameState.NewGame(); gameObject.AddComponent<Sound>(); gameObject.AddComponent<Combat>(); UI.Build(transform); gameObject.AddComponent<CombatHud>(); gameObject.AddComponent<Guide>(); SceneManager.sceneLoaded += OnScene;
        }
        void Start() { Keys.Mend(); Settings.Apply(); if (!Application.isEditor && !Application.isBatchMode) Application.runInBackground = false; }   // switching to another window pauses the game
        void OnDestroy() { if (I == this) { SceneManager.sceneLoaded -= OnScene; I = null; } }
        void OnScene(Scene s, LoadSceneMode m)
        {
            Zone = FindObjectOfType<Zone>(); placed = false; Combat.I.Clear(); Combat.Foes.Clear(); Cursor.visible = true; Cursor.lockState = CursorLockMode.None; Settings.Look(); if (Zone == null) { Sound.Ambience(null); return; }
            State.zone = s.name; if (Zone.outdoors) new GameObject("Life", typeof(Wildlife), typeof(Crowd), typeof(Happenings)); Sound.Music(Zone.track); Sound.Ambience(Zone.ambience); Soundscape.Enter(Zone); Airborne.Enter(Zone); Shower.Enter(Zone);
        }
        /// Whether a saved place can still be walked from. Towns change between versions, and nobody should wake up walled in.
        bool Open(Vector3 at)
        {
            if (!Zone.outdoors || !Zone.defaultSpawn) return true; if (!RPG.Zone.Snap(at, 12, out var here) || !RPG.Zone.Snap(Zone.defaultSpawn.position, 12, out var home)) return false;
            if (RPG.Zone.Reachable(home, here)) return true; var boat = FindObjectOfType<Boat>(); return boat && RPG.Zone.Snap(boat.isleLand, 6, out var isle) && RPG.Zone.Reachable(isle, here);
        }
        void Update()
        {
            if (Zone != null && !placed && PlayerController.I != null)
            {
                placed = true; var at = Zone.defaultSpawn ? Zone.defaultSpawn.position : PlayerController.I.transform.position;
                if (State.hasPos) { if (Open(State.pos)) at = State.pos; State.hasPos = false; } else if (!string.IsNullOrEmpty(spawn)) { var g = GameObject.Find(spawn); if (g) at = g.transform.position; }
                spawn = null; PlayerController.I.Party(); PlayerController.I.Warp(at); GameState.Notify(); autoAt = Mathf.Min(autoAt, 1.5f);
            }
            if (InWorld) State.playTime += Time.unscaledDeltaTime; UI.Tick(); if (InWorld && !Fighting) { var p = PlayerController.I ? Place.At(PlayerController.I.transform.position) : null; if (p && !string.IsNullOrEmpty(p.track)) Zone.track = p.track; }
            AutoSave(); if (!Cheer.Up) Lesson.Tick(); Tale.Tick();
            if (InWorld && !Busy && !InCutscene && UI.MenuKey) Run(Menus.Main()); else if (InWorld && !Busy && !InCutscene && !Fighting && !Boat.Current && UI.PhotoKey) Run(Photo.Open()); else if (InWorld && !Busy && !InCutscene && !Fighting && UI.MapKey) Run(MapView.Full()); else if (InWorld && !Busy && !InCutscene && UI.GuideKey) Guide.I.Ask();
        }

        /// Tests and the build check run without a window and must never touch the player's save, unless they ask to.
        public static bool TestAuto; float autoAt = 120; string mark; public static float SavedAt = -99;
        /// Saves by itself, but only in a quiet moment: never in a fight, a conversation, a cutscene or out on the water.
        void AutoSave()
        {
            if (!InWorld || !placed || Settings.Auto.Value == 0 || !TestAuto && (Application.isEditor || Application.isBatchMode)) return; autoAt -= Time.unscaledDeltaTime; if (autoAt > 0 && Time.frameCount % 30 != 0) return;
            string now = string.Join(",", State.quests.ConvertAll(q => q.id + q.done)) + State.party.Count; if (now != mark) { if (mark != null) autoAt = Mathf.Min(autoAt, 1); mark = now; }
            if (autoAt > 0 || Busy || InCutscene || Fighting || Boat.Current || !PlayerController.I || !PlayerController.I.Hero || !PlayerController.I.Hero.Alive) return;
            autoAt = 120; try { Save(); SavedAt = Time.unscaledTime; } catch (System.Exception e) { Debug.LogWarning("Autosave failed: " + e.Message); }
        }

        /// Runs an event (dialogue, menu, cutscene) while the world is paused for the player.
        public void Run(IEnumerator r) => StartCoroutine(Wrap(r));
        IEnumerator Wrap(IEnumerator r) { busy++; try { yield return StartCoroutine(r); yield return null; } finally { busy--; } }
        /// Closes whatever window or event is open (used by automated tests).
        public void CloseAll() { StopAllCoroutines(); busy = 0; InCutscene = false; DayNight.Force = null; if (CameraRig.I && Photo.On) CameraRig.I.Script = null; Photo.On = false; foreach (Transform w in UI.Root) Destroy(w.gameObject); }

        public void Travel(string scene, string at) => Run(TravelTo(scene, at));
        IEnumerator TravelTo(string scene, string at) { yield return UI.Fade(1); spawn = at; yield return Waiting.For(SceneManager.LoadSceneAsync(scene)); yield return null; yield return null; yield return UI.Fade(0); }
        public IEnumerator WakeAtInn()
        {
            if (State.Flag("home")) { yield return HomeBed.Wake(); yield break; } State.gold -= State.gold / 5; foreach (var m in State.party) m.Restore(); State.Pass(Mathf.Repeat(8 - State.hour, 24)); yield return TravelTo("Interiors", "InnBed");
            yield return UI.Say(null, null, new[] { "You wake at the inn. Someone carried you back, and your purse is a little lighter." });
        }
        public void NewGame(int slot = 0) { if (slot > 0) GameState.Slot = slot; mark = null; State = GameState.NewGame(); WrittenAt = -1; Run(Opening()); }
        IEnumerator Opening() { yield return UI.Fade(1, .6f); Sound.Music(null); yield return Cutscene.Opening(); }
        /// Brings a place in behind a black screen.
        public IEnumerator Bring(string scene, string at) { spawn = at; yield return Waiting.For(SceneManager.LoadSceneAsync(scene)); yield return null; yield return null; }
        public bool Continue(int slot = 0) { if (slot > 0) GameState.Slot = slot; var s = GameState.Load(); if (s == null) return false; State = s; Temper.Sync(s); if (!Application.CanStreamedLevelBeLoaded(s.zone)) { s.zone = FirstScene; s.hasPos = false; } Run(Resume(s.zone)); return true; }
        IEnumerator Resume(string scene) { yield return TravelTo(scene, null); if (State.Q("m1") != null) yield return Tale.Recap(); }
        public void Save() { if (PlayerController.I) { State.pos = Boat.SafeSpot; State.hasPos = true; } State.Save(); State.hasPos = false; WrittenAt = Time.unscaledTime; }
        /// When this game was last written to disk, for the question before leaving.
        public static float WrittenAt = -1; public static string LastSaved { get { if (WrittenAt < 0) return "Nothing has been saved since you started playing."; int m = (int)((Time.unscaledTime - WrittenAt) / 60); return m < 1 ? "Last saved less than a minute ago." : m == 1 ? "Last saved a minute ago." : $"Last saved {m} minutes ago."; } }
        public void ToTitle() => Travel(Title, null);
    }
}
