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
            I = this; State = GameState.NewGame(); gameObject.AddComponent<Sound>(); gameObject.AddComponent<Combat>(); UI.Build(transform); gameObject.AddComponent<CombatHud>(); SceneManager.sceneLoaded += OnScene;
        }
        void Start() => Settings.Apply();
        void OnDestroy() { if (I == this) { SceneManager.sceneLoaded -= OnScene; I = null; } }
        void OnScene(Scene s, LoadSceneMode m)
        {
            Zone = FindObjectOfType<Zone>(); placed = false; Combat.I.Clear(); Combat.Foes.Clear(); Cursor.visible = true; Cursor.lockState = CursorLockMode.None; Settings.Look(); if (Zone == null) { Sound.Ambience(null); return; }
            State.zone = s.name; Sound.Music(Zone.track); Sound.Ambience(Zone.ambience);
        }
        void Update()
        {
            if (Zone != null && !placed && PlayerController.I != null)
            {
                placed = true; var at = Zone.defaultSpawn ? Zone.defaultSpawn.position : PlayerController.I.transform.position;
                if (State.hasPos) { at = State.pos; State.hasPos = false; } else if (!string.IsNullOrEmpty(spawn)) { var g = GameObject.Find(spawn); if (g) at = g.transform.position; }
                spawn = null; PlayerController.I.Party(); PlayerController.I.Warp(at); GameState.Notify();
            }
            if (InWorld) State.playTime += Time.unscaledDeltaTime; UI.Tick(); if (InWorld && !Fighting) { var p = PlayerController.I ? Place.At(PlayerController.I.transform.position) : null; if (p && !string.IsNullOrEmpty(p.track)) Zone.track = p.track; }
            if (InWorld && !Busy && !InCutscene && UI.MenuKey) Run(Menus.Main());
        }

        /// Runs an event (dialogue, menu, cutscene) while the world is paused for the player.
        public void Run(IEnumerator r) => StartCoroutine(Wrap(r));
        IEnumerator Wrap(IEnumerator r) { busy++; try { yield return StartCoroutine(r); yield return null; } finally { busy--; } }
        /// Closes whatever window or event is open (used by automated tests).
        public void CloseAll() { StopAllCoroutines(); busy = 0; InCutscene = false; DayNight.Force = null; foreach (Transform w in UI.Root) Destroy(w.gameObject); }

        public void Travel(string scene, string at) => Run(TravelTo(scene, at));
        IEnumerator TravelTo(string scene, string at) { yield return UI.Fade(1); spawn = at; yield return SceneManager.LoadSceneAsync(scene); yield return null; yield return null; yield return UI.Fade(0); }
        public IEnumerator WakeAtInn()
        {
            State.gold -= State.gold / 5; foreach (var m in State.party) m.Restore(); State.hour = 8; yield return TravelTo("Interiors", "InnBed");
            yield return UI.Say(null, null, new[] { "You wake at the inn. Someone carried you back, and your purse is a little lighter." });
        }
        public void NewGame() { State = GameState.NewGame(); Run(Opening()); }
        IEnumerator Opening()
        {
            yield return UI.Fade(1, .6f); Sound.Music(null); yield return Cutscene.Pages("They say every road ends at the sea.", "Yours ended on a creaking boat, with a worn sword, a hundred gold and no plan at all.", "Port Halewick was hiring."); yield return TravelTo(FirstScene, null);
        }
        public bool Continue() { var s = GameState.Load(); if (s == null) return false; State = s; Travel(s.zone, null); return true; }
        public void Save() { if (PlayerController.I) { State.pos = PlayerController.I.transform.position; State.hasPos = true; } State.Save(); State.hasPos = false; }
        public void ToTitle() => Travel(Title, null);
    }
}
