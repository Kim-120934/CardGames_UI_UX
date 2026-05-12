using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OpenOptions()
    {
        Debug.Log("Opciones");
    }

    public void OpenCredits()
    {
        Debug.Log("Créditos");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}