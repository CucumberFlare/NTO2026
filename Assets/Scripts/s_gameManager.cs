using UnityEngine;
using UnityEngine.SceneManagement;

public class s_gameManager : MonoBehaviour
{
    private int TitleScreen = 0;
    private int GameScreen = 1;
    private int EndScreen_1 = 3;
    private int EndScreen_2 = 4;
    private int EndScreen_3 = 5;
    
    public void Title()
    {
        SceneManager.LoadScene(TitleScreen);
    }

    public void Game()
    {
        SceneManager.LoadScene(GameScreen);
    }

    public void OnApplicationQuit()
    {
        Application.Quit();
    }
}
