using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Dreamteck.Splines;
using Unity.VisualScripting;
using UnityEngine;

[ExecuteInEditMode]
public class LevelControl : MonoBehaviour
{
    public Tile tile;
    public int width;
    public int height;
    public GameObject Environment;
    public Camera Camera;
    public SplineComputer SplineComputer;
    public int Health = 100;

    [HideInInspector]
    public List<TileType> tileTypes = new List<TileType>();
    [SerializeField]
    public List<Tile> tiles = new List<Tile>();
    public List<Tile> WayPoints = new List<Tile>();
    // Start is called before the first frame update
    void Start()
    {
        transform.parent.GetComponentInChildren<EnemySpawnController>().SpawnPoint = tiles.Where(tile => tile.Type == TileType.SpawnPoint).FirstOrDefault().transform;
        _tileVisitedClear();
        GenerateWayList();
        UpdateSplinePoint();
    }

    void UpdateSplinePoint()
    {
        SplinePoint[] points = new SplinePoint[WayPoints.Count];
        for (int i = 0; i < WayPoints.Count; i++)
        {
            points[i] = new SplinePoint(WayPoints[i].transform.position + Vector3.up);
        }
        SplineComputer.SetPoints(points);
    }
    // Update is called once per frame
    void Update()
    {

    }

    public void OnSizeChanged()
    {
        Camera = GameObject.Find("Camera").GetComponent<Camera>();
        // Yüksek ve genişliğin 1'den küçük olmasını engelle
        if (width < 1) width = 1;
        if (height < 1) height = 1;

        // Harita boyutu değiştiyse veriyi sıfırla
        if (tileTypes.Count != width * height)
        {
            ResetMapData();
            // Haritayı hemen yeniden oluştur
            // ! Oyun çalışırken sürekli Update çağrılmasını engellemek için
            // ! sadece editör modunda çalışacak bir kontrol ekleyebilirsiniz
            if (!Application.isPlaying)
            {
                GenerateMap();
                Camera.SetCameraPosition();
            }
        }
    }
    public void ResetMapData()
    {
        tileTypes.Clear();
        int childCount = Environment.transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            DestroyImmediate(Environment.transform.GetChild(0).gameObject);
        }
        for (int i = 0; i < width * height; i++)
        {
            tileTypes.Add(TileType.Grass); // Varsayılan değer
        }
    }
    public void GenerateMap()
    {
        tiles = new List<Tile>();
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Vector3 position = new Vector3(j * 2, 0, i * -2);
                TileType tileType = tileTypes[i * width + j];
                Tile newTile = Instantiate(tile, position, Quaternion.identity, Environment.transform);
                newTile.Type = tileType;
                tiles.Add(newTile);
            }
        }
    }

    void GenerateWayList()
    {
        WayPoints = new List<Tile>();
        Tile spawnPoint = tiles.Where(item => item.Type == TileType.SpawnPoint).First();
        Tile endPoint = tiles.Where(item => item.Type == TileType.EndPoint).First();
        Tile point = spawnPoint;
        while (true)
        {
            point.isVisited = true;
            WayPoints.Add(point);
            point = GetNeighbor(point);
            if (point == null)
            {
                WayPoints.Add(endPoint);
                break;
            }
        }
    }
    void _tileVisitedClear()
    {
        tiles.ForEach(item => item.isVisited = false);
    }
    Tile GetNeighbor(Tile point)
    {
        float pointX = point.transform.position.x;
        float pointZ = point.transform.position.z;
        float left = pointX - 2;
        float right = pointX + 2;
        float down = pointZ - 2;
        float top = pointZ + 2;
        return tiles.Where(item => ((
                                        (pointZ == item.transform.position.z && left == item.transform.position.x) ||
                                        (pointZ == item.transform.position.z && right == item.transform.position.x) ||
                                        (pointX == item.transform.position.x && down == item.transform.position.z) ||
                                        (pointX == item.transform.position.x && top == item.transform.position.z)
                                        ) &&
                                        item.Type == TileType.Way &&
                                        !item.isVisited)).FirstOrDefault();
    }
    public void OnMapChanged()
    {
        for (int i = 0; i < tileTypes.Count; i++)
        {
            tiles[i].Type = tileTypes[i];
        }
    }

    public void UpdateMapHealth(int damage)
    {
        Health -= damage;
        CanvasController.Instance.HealthUIUpdate(Health);
        if (Health <= 0)
        {
            List<GameObject> enemies = new List<GameObject>(EnemyControl.Enemies);
            foreach (var enemy in enemies)
            {
                if (enemy != null)
                {
                    enemy.GetComponent<EnemyMoveControl>().DestroyEnemy();
                }
            }
            LevelManager.Instance.GameOver();
        }
    }

}
