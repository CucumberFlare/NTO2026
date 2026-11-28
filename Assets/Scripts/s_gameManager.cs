using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class s_gameManager : MonoBehaviour
{
    public Animator transitionAnim;
    public float transitionTime = 1f;

    private int TitleScreen = 0;
    private int GameScreen = 1;
    private int PerfectEndScreen = 2;
    private int GoodEndScreen = 3;
    private int BadEndScreen = 4;

    public void Title()
    {
        StartCoroutine(LoadSceneWithFade(TitleScreen));
    }

    public void Game()
    {
        StartCoroutine(LoadSceneWithFade(GameScreen));
    }


    public void CheckEnding(int curedPatients, int totalPatients)
    {
        if (totalPatients <= 0)
        {
            StartCoroutine(LoadSceneWithFade(BadEndScreen));
            return;
        }

        if (curedPatients >= totalPatients)
        {
            StartCoroutine(LoadSceneWithFade(PerfectEndScreen));
        }
        else if (curedPatients >= totalPatients / 2)
        {
            StartCoroutine(LoadSceneWithFade(GoodEndScreen));
        }
        else
        {
            StartCoroutine(LoadSceneWithFade(BadEndScreen));
        }
    }

    private IEnumerator LoadSceneWithFade(int sceneIndex)
    {
        if (transitionAnim != null)
        {
            transitionAnim.SetTrigger("StartFade");
            yield return new WaitForSeconds(transitionTime);
        }

        SceneManager.LoadScene(sceneIndex);
    }

    public void OnApplicationQuit()
    {
        Application.Quit();
    }
}
