using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private TMP_Text promptText;

    private KeyCode displayedKey;
    private bool hasDisplayedKey;

    public void Show(KeyCode key)
    {
        if (!hasDisplayedKey || displayedKey != key)
        {
            promptText.text = $"Press {key} to Interact";
            displayedKey = key;
            hasDisplayedKey = true;
        }

        if (!promptRoot.activeSelf)
        {
            promptRoot.SetActive(true);
        }
    }

    public void Hide()
    {
        if (promptRoot.activeSelf)
        {
            promptRoot.SetActive(false);
        }
    }
}
