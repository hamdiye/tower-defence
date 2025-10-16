using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject[] levels;
    public GameObject level;
    public MenuController MenuController;
    public Camera Camera;
    public static LevelManager Instance;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private int _currentLevel;

    public int CurrentLevel
    {
        get => _currentLevel;
        set
        {
            if (_currentLevel == value) return;
            _currentLevel = value;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        _currentLevel = PlayerPrefs.GetInt("level", 0);
    }
    // Update is called once per frame
    void Update()
    {

    }
    public void OpenLevel()
    {
        if (level.transform.childCount > 0)
        {
            Destroy(level.transform.GetChild(0).gameObject);
        }
        CoinController.Instance.Coin = 500f;
        GameObject newlevel = Instantiate(levels[_currentLevel % 3], level.transform.position, Quaternion.identity, level.transform);
        CanvasController.Instance.WaveControl = newlevel.GetComponentInChildren<WaveControl>();
        CanvasController.Instance.InitializeUI();
        Camera.SetCameraPosition();

    }

    public void LevelComplete()
    {
        _currentLevel += 1;
        PlayerPrefs.SetInt("level", _currentLevel);
        MenuController.LevelCompleteScreenTrigger(true);
    }

    public void GameOver()
    {
        MenuController.GameOverScreenTrigger(true);
    }
}
