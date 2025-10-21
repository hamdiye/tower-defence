using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinController : MonoBehaviour
{

    [SerializeField]
    private float _coin;
    public float Coin
    {
        get => _coin;
        set
        {
            _coin = value;
            UIMethodUpdates();
        }
    }
    public static CoinController Instance;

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
    // Start is called before the first frame update
    void Start()
    {
        UpdateCoin(0, 0);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void UpdateCoin(float spendCoin, float rewardCoin)
    {
        _coin -= spendCoin;
        _coin += rewardCoin;
        Coin = _coin;
    }

    public void UIMethodUpdates()
    {
        CanvasController.Instance.CoinUIUpdate(_coin);
        CanvasController.Instance.TowerSelectPanel.UpdateTowerCardEnable();
    }
    
}
