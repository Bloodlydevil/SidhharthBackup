using UnityEngine;

public interface IInteractable 
{   
    void Interact(); 
   bool HasInteracted { get; }
}
