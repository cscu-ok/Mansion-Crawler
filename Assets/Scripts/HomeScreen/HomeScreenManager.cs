using UnityEngine;
using UnityEngine.SceneManagement; 

public class HomeScreenManager : MonoBehaviour
{

    [SerializeField] GameObject[] screens;
    [SerializeField] GameObject HOME_SCREEN;
    [SerializeField] GameObject SETTINGS_SCREEN;

    public void Start()
    {
        SwitchToHomeScreen();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Main");
    }
    
    public void SwitchToHomeScreen()
    {
        foreach(GameObject screen in screens)
        {
            screen.SetActive(false);
        }

        HOME_SCREEN.SetActive(true);
    }

    public void SwitchToSettingsScreen()
    {
        foreach(GameObject screen in screens)
        {
            screen.SetActive(false);
        }

        SETTINGS_SCREEN.SetActive(true);
    }
    
}
