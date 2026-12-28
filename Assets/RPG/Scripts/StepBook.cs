using UnityEngine;

namespace RPG
{
    /// The footsteps for each kind of ground, gathered once in the editor (RPG/Fine/Set up) into Resources/StepBook.
    public class StepBook : ScriptableObject
    { [System.Serializable] public class Kind { public string name; public float vol = 1; public AudioClip[] clips; } public Kind[] kinds; static StepBook book; public static StepBook I => book ? book : book = Resources.Load<StepBook>("StepBook"); public Kind Of(string name) { foreach (var k in kinds) if (k.name == name) return k; return null; } }
}
