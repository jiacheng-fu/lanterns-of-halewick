using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Persistent root: owns the save data, the UI, scene travel and battles.
    public class Game : MonoBehaviour
    {
        public static Game I { get; private set; }
        public GameState State = new GameState(); public Zone Zone { get; private set; } public Battle Battle { get; private set; }
        public const string Title = "MainMenu", FirstScene = "game";
        int busy; AudioSource music; string spawn; bool placed;
        public bool Fighting { get; private set; } public bool Busy => busy > 0; public bool InWorld => Zone != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot() { if (I == null) { var g = new GameObject("RPG Game"); DontDestroyOnLoad(g); g.AddComponent<Game>(); } }
        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this; State = GameState.NewGame(); Battle = gameObject.AddComponent<Battle>(); UI.Build(transform);
            music = gameObject.AddComponent<AudioSource>(); music.loop = true; music.volume = .32f; SceneManager.sceneLoaded += OnScene;
        }
        void OnDestroy() { if (I == this) { SceneManager.sceneLoaded -= OnScene; I = null; } }
        void OnScene(Scene s, LoadSceneMode m)
        {
            Zone = FindObjectOfType<Zone>(); placed = false; Time.timeScale = 1; Cursor.visible = true; Cursor.lockState = CursorLockMode.None; if (Zone == null) { music.Stop(); return; }
            State.zone = s.name; if (Zone.music != null && music.clip != Zone.music) { music.clip = Zone.music; music.Play(); } else if (!music.isPlaying) music.Play();
        }
        void Update()
        {
            if (Zone != null && !placed && PlayerController.I != null)
            {
                placed = true; var at = Zone.defaultSpawn ? Zone.defaultSpawn.position : PlayerController.I.transform.position;
                if (State.hasPos) { at = State.pos; State.hasPos = false; } else if (!string.IsNullOrEmpty(spawn)) { var g = GameObject.Find(spawn); if (g) at = g.transform.position; }
                spawn = null; PlayerController.I.Warp(at); GameState.Notify();
            }
            if (InWorld) State.playTime += Time.unscaledDeltaTime; UI.Tick();
            if (InWorld && !Busy && UI.MenuKey) Run(Menus.Main());
        }

        /// Runs an event (dialogue, menu, battle) while the world is paused for the player.
        public void Run(IEnumerator r) => StartCoroutine(Wrap(r));
        IEnumerator Wrap(IEnumerator r) { busy++; try { yield return StartCoroutine(r); yield return null; } finally { busy--; } }

        /// Closes whatever window or event is open (used by automated tests).
        public void CloseAll() { StopAllCoroutines(); busy = 0; Fighting = false; foreach (Transform w in UI.Root) Destroy(w.gameObject); }

        public void Travel(string scene, string at) => Run(TravelTo(scene, at));
        IEnumerator TravelTo(string scene, string at) { yield return UI.Fade(1); spawn = at; yield return SceneManager.LoadSceneAsync(scene); yield return null; yield return null; yield return UI.Fade(0); }

        public void StartBattle(string[] group, string flag) => Run(DoBattle(group, flag));
        IEnumerator DoBattle(string[] group, string flag)
        {
            yield return UI.Fade(1, .25f); Fighting = true; yield return Battle.Fight(group, flag != null); Fighting = false;
            if (Battle.Won) { if (flag != null) { State.SetFlag(flag); GameState.Notify(); } yield return UI.Fade(0); yield break; }
            if (Battle.Fled) { yield return UI.Fade(0); yield break; }
            // Defeat: wake at the inn, poorer but alive.
            State.gold -= State.gold / 5; foreach (var m in State.party) m.Restore(); yield return TravelTo(FirstScene, "InnSpawn");
            yield return UI.Say(null, null, new[] { "You wake at the inn. Someone carried you back, and your purse is a little lighter." });
        }

        public void NewGame() { State = GameState.NewGame(); Travel(FirstScene, null); }
        public bool Continue() { var s = GameState.Load(); if (s == null) return false; State = s; Travel(s.zone, null); return true; }
        public void Save() { if (PlayerController.I) { State.pos = PlayerController.I.transform.position; State.hasPos = true; } State.Save(); State.hasPos = false; }
        public void ToTitle() => Travel(Title, null);
    }
}
