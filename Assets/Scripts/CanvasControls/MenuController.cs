using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject startMenuCanvas;
    public GameObject levelCompleteMenuCanvas;
    public GameObject gameOverMenuCanvas;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartButton()
    {
        startMenuCanvas.SetActive(false);
        LevelManager.Instance.OpenLevel();
    }

    public void LevelCompleteScreenTrigger(bool isOpen)
    {
        levelCompleteMenuCanvas.SetActive(isOpen);
    }

    public void NextLevelButton()
    {
        LevelCompleteScreenTrigger(false);
        LevelManager.Instance.OpenLevel();
    }

    public void RetryButton()
    {
        GameOverScreenTrigger(false);
        LevelManager.Instance.OpenLevel();
    }

    public void GameOverScreenTrigger(bool isOpen)
    {
        gameOverMenuCanvas.SetActive(isOpen);
    }
}
