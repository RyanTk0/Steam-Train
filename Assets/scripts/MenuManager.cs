using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("clicou");
        SceneManager.LoadScene("train");
    }

    public void ExitGame()
    {
        Debug.Log("Saiu do jogo!");
        Application.Quit();
    }
}