using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Something that hangs on a building: roses, window boxes, signs, flags, lamp glows. It fades together with what it hangs on, and flags also when they cover the player.
    public class Cling : MonoBehaviour
    {
        public static readonly List<Cling> All = new List<Cling>();
        public Transform[] to; public bool self, found; [System.NonSerialized] public Veil.Piece piece; [System.NonSerialized] public Veil.Piece[] owners;
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
    }
}
