using UnityEngine;
using UnityEngine.SceneManagement;

public class s_gameManager : MonoBehaviour
{
    private int TitleScreen = 0;
    private int GameScreen = 1;
    private int PerfectEndScreen = 3;
    private int GoodEndScreen = 4;
    private int BadEndScreen = 5;

    public void Title()
    {
        SceneManager.LoadScene(TitleScreen);
    }

    public void Game()
    {
        SceneManager.LoadScene(GameScreen);
    }


    public void CheckEnding(int curedPatients, int totalPatients)
    {
        if (totalPatients <= 0)
        {
            SceneManager.LoadScene(BadEndScreen);
            return;
        }

        if (curedPatients >= totalPatients)
        {
            SceneManager.LoadScene(PerfectEndScreen);
        }
        else if (curedPatients >= totalPatients / 2)
        {
            SceneManager.LoadScene(GoodEndScreen);
        }
        else
        {
            SceneManager.LoadScene(BadEndScreen);
        }
    }

    public void OnApplicationQuit()
    {
        Application.Quit();
    }
}
