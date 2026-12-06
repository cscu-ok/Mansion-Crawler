using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private UnityEvent onInteract = new UnityEvent();
    [SerializeField] private bool isAvailable = true;

    public bool CanInteract
    {
        get { return isAvailable && isActiveAndEnabled; }
        set { isAvailable = value; }
    }

    public void Interact()
    {
        if (CanInteract)
        {
            onInteract.Invoke();
        }
    }
}
