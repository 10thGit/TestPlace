using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuView : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void OnClickStart()
    {
        SceneManager.LoadScene("TestScene");
    }

    public void OnClickExit()
    {
        Application.Quit();
    }
}
