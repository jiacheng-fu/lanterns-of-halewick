using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    public interface IInteractable { string Prompt { get; } bool Usable { get; } Vector3 Position { get; } void Interact(); }
}
