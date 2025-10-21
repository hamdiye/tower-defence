using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerCard : MonoBehaviour
{
    public TowerType towerType;
    public Tower tower;
    public Tile tile;
    public TowerMenuControl towerMenuControl;
    private bool _isEnable;
    
    public bool IsEnable
    {
        get => _isEnable;
        set
        {
            _isEnable = value;
            gameObject.transform.GetChild(0).GetComponent<Button>().interactable = _isEnable;
        }
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void AddTowerButton()
    {
        Debug.Log("Add Tower Button");
        towerMenuControl.isActive = false;
        tile.BuildTower(towerType);
        towerMenuControl.UpdateTowerCardEnable();
    }
}
