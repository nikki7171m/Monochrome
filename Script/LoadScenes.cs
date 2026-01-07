using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScenes : MonoBehaviour
{
    public void LoadScenesMenu()
    {
        SceneManager.LoadScene("Menu");
    }
    public void LoadScenesGamePlay()
    {
        SceneManager.LoadScene("GamePlay");
    }
    public void LoadScenesLastScore()
    {
        SceneManager.LoadScene("LastScore");
    }
    public void LoadScenestutorial()
    {
        SceneManager.LoadScene("tutorial");
    }
}
