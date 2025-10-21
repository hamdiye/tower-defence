using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerMenuControl : MonoBehaviour
{
    public TowerData_SO TowerData_SO;
    public TowerCard TowerCard;
    private bool _isActive;
    private Tile _selectedTile;
    public bool isActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value) return;
            _isActive = value;
            gameObject.SetActive(_isActive);
            Debug.Log(gameObject.activeSelf);
        }
    }
    public Tile selectedTile
    {
        get => _selectedTile;
        set
        {
            if (_selectedTile == value) return;
            _selectedTile = value;
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).GetComponent<TowerCard>().tile = value;
            }
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        float radius = 250f;
        for (int i = 0; i < TowerData_SO.TowerDatas.Count; i++)
        {
            Tower tower = TowerData_SO.TowerDatas[i];
            TowerCard prefab = Instantiate(TowerCard, gameObject.transform.position, Quaternion.identity, gameObject.transform);
            GameObject prefabImage = prefab.transform.GetChild(0).Find("Image").gameObject;
            prefabImage.GetComponent<Image>().sprite = tower.image;
            prefab.transform.GetChild(0).Find("Name").GetComponent<TextMeshProUGUI>().text = tower.TowerType.ToString();
            prefab.towerType = tower.TowerType;
            prefab.tower = tower;
            prefab.tile = _selectedTile;
            prefab.IsEnable = CoinController.Instance.Coin >= tower.price;
            prefab.towerMenuControl = gameObject.GetComponent<TowerMenuControl>();
            prefab.transform.GetChild(0).Find("Price").GetComponent<TextMeshProUGUI>().text = tower.price.ToString();

            float angle = i * (360 / TowerData_SO.TowerDatas.Count);
            float rad = angle * Mathf.Deg2Rad;

            Vector2 pos = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;

            RectTransform child = transform.GetChild(i) as RectTransform;
            child.localPosition = pos;
            child.localRotation = Quaternion.identity;
        }
    }

    public void UpdateTowerCardEnable()
    {
        for (int i = 1; i < transform.childCount; i++)
        {
            TowerCard towerCard = transform.GetChild(i).GetComponent<TowerCard>();
            towerCard.IsEnable = CoinController.Instance.Coin >= towerCard.tower.price;
        }
    }
}
