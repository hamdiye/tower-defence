using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CanvasController : MonoBehaviour
{
    public static Action OnStartButtonClicked;
    public TextMeshProUGUI WaveIndex;
    public TextMeshProUGUI WaveCount;
    public WaveControl WaveControl;
    public TextMeshProUGUI HealthCount;
    public Image HealthImage;
    public TextMeshProUGUI CoinText;
    public TowerMenuControl TowerSelectPanel;

    public static CanvasController Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // sahne değişse bile silinmez
        }
        else
        {
            Destroy(gameObject); // ikinci kopyayı engelle
        }
    }

    void Start()
    {
    }

    public void InitializeUI()
    {
        HealthCount.text = "100";
        WaveCount.text = WaveControl.WaveDatas.Count.ToString();
        HealthImage.fillAmount = 1;
        UpdateWaveText(0);
        TowerSelectPanel.isActive = false;
        TowerSelectPanel.selectedTile = null;
    }
    public void StartButtonClick()
    {
        OnStartButtonClicked?.Invoke();
    }
    public void UpdateWaveText(int index)
    {
        WaveIndex.text = index.ToString();
    }

    public void HealthUIUpdate(int health)
    {
        HealthCount.text = health.ToString();
        float amount = health / 100f;
        HealthImage.fillAmount = amount;
    }

    public void EnemyHealthUIUpdate(int health, GameObject EnemyHealthBar)
    {
        EnemyHealthBar.GetComponentInChildren<TextMeshProUGUI>().text = health.ToString();
        Image HealthImage = EnemyHealthBar.GetComponentsInChildren<Image>()[1];
        float amount = health / 100f;
        HealthImage.fillAmount = amount;
    }

    public void CoinUIUpdate(float coin)
    {
        CoinText.text = coin.ToString();
    }

    public void TowerSelectionMenuTrigger(Tile tile)
    {
        bool isActive = TowerSelectPanel.isActive;
        TowerSelectPanel.isActive = !isActive;
        TowerSelectPanel.selectedTile = tile;
    }
}
