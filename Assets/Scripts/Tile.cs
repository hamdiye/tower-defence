using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

[System.Serializable]
public enum TileType { Water, Way, Grass, SpawnPoint, Tree, EndPoint }
[SelectionBase]
public class Tile : MonoBehaviour
{
    [SerializeField]
    [OnValueChanged(nameof(OnTileTypeChange))]
    private TileType type;
    public bool isVisited = false;
    public List<TilePrefabs> tilePrefabs;
    public TowerData_SO towerData_SO;
    public TileType Type
    {
        get
        {
            return type;
        }
        set
        {
            type = value;
            SetTileType();
        }
    }
    // public static void TileSelected(Tile tile)
    // {
    //     OnTileSelected?.Invoke(tile);
    // }
    private void OnTileTypeChange()
    {
        SetTileType();
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void OnMouseDown()
    {
        TileClick();
    }

    void TileClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                TileType type = hit.collider.gameObject.GetComponent<Tile>().Type;
                if (!CanvasController.Instance.TowerSelectPanel.isActive)
                {
                    if (type == TileType.Grass || type == TileType.Tree)
                    {
                        Vector3 posi = UnityEngine.Camera.main.WorldToScreenPoint(hit.collider.gameObject.transform.position);
                        CanvasController.Instance.TowerSelectPanel.gameObject.transform.position = posi;
                        CanvasController.Instance.TowerSelectionMenuTrigger(hit.collider.gameObject.GetComponent<Tile>());
                    }
                }
            }
        }
    }

    void SetTileType()
    {
        DestroyPrevElement();
        List<GameObject> tileTypePrefabs = tilePrefabs[(int)type].Prefabs;
        GameObject item = tileTypePrefabs[Random.Range(0, tileTypePrefabs.Count)];
        Transform parent = gameObject.transform.GetChild(0);
        GameObject newObj = Instantiate(item, parent.position, Quaternion.identity, parent);
        newObj.transform.localPosition += Vector3.up;
    }

    void DestroyPrevElement()
    {
        if (gameObject.transform.GetChild(0).childCount > 0)
        {
            DestroyImmediate(gameObject.transform.GetChild(0).transform.GetChild(0).gameObject);
        }
    }

    public void BuildTower(TowerType towerType)
    {
        Debug.Log(towerType);
        Tower tower = towerData_SO.TowerDatas.Where(t => t.TowerType == towerType).FirstOrDefault();
        float currentPrice = CoinController.Instance.Coin;
        if (currentPrice < tower.price)
        {
            return;
        }
        DestroyPrevElement();
        Transform parent = gameObject.transform.GetChild(0);
        GameObject newTower = Instantiate(tower.Prefabs, parent);
        newTower.transform.localPosition = new Vector3(0, 0, 0);
        newTower.transform.localPosition += Vector3.up;
        GameObject rangeObje = Instantiate(newTower.GetComponent<TowerBase>().TowerRange, newTower.transform.position, Quaternion.Euler(90, 0, 0), newTower.transform);
        rangeObje.transform.localScale = new Vector3(tower.range * 2, tower.range * 2, 1);
        rangeObje.transform.localPosition += new Vector3(0, 0.1f, 0);
        CoinController.Instance.UpdateCoin(tower.price, 0);
    }
}

[System.Serializable]
public class TilePrefabs
{
    public TileType TileType;
    public List<GameObject> Prefabs;
}
