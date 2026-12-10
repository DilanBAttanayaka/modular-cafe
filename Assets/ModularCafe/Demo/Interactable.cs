using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>Base class for anything the player can interact with by pressing E.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public abstract void Interact();
    }
}
