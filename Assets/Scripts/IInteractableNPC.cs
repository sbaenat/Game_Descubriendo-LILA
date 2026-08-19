using UnityEngine;

public interface IInteractableNPC
{
    GameObject menuUI { get; }
    Transform transform { get; }

    void OnPlayerEnter();
    void OnPlayerExit();
}
