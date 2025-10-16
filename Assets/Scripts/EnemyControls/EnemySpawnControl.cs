using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawnController : MonoBehaviour
{
    public LevelControl LevelControl;
    [HideInInspector]
    public Transform SpawnPoint;
    public WaveControl WaveControl;
    public EnemyData_SO EnemyData_SO;
    public GameObject Enemies;
    public GameObject EnemyHealthBar;
    private int _waveIndex = 0;

    void Start()
    {
        Enemies = GameObject.Find("Enemies");
        SpawnPoint = LevelControl.tiles.Where(item => item.Type == TileType.SpawnPoint).First().transform;
    }
    void OnEnable()
    {
        CanvasController.OnStartButtonClicked += GetAttack;
    }
    void OnDisable()
    {
        CanvasController.OnStartButtonClicked -= GetAttack;
    }

    public void GetAttack()
    {
        StartCoroutine(Attack());
    }
    IEnumerator Attack()
    {
        if (WaveControl.WaveDatas.Count <= _waveIndex || Enemies.transform.childCount != 0)
        {
            yield break;
        }
        List<WaveEnemyData> enemies = WaveControl.WaveDatas[_waveIndex].WaveEnemies;
        for (int i = 0; i < enemies.Count; i++)
        {
            WaveEnemyData enemy = enemies[i];
            for (int item = 0; item < enemy.EnemyCount; item++)
            {
                Enemy enemyObje = EnemyData_SO.EnemyDatas.Where(e => e.EnemyType == enemy.EnemyType && e.Size == enemy.EnemySize).FirstOrDefault();
                GameObject newObje = Instantiate(enemyObje.Prefabs, SpawnPoint.position, Quaternion.identity, Enemies.transform);
                newObje.GetComponent<EnemyMoveControl>().LevelControl = LevelControl;
                newObje.GetComponent<EnemyMoveControl>().Speed = enemyObje.Speed;
                newObje.GetComponent<EnemyMoveControl>().Damage = enemyObje.Damage;
                newObje.GetComponent<EnemyHealthController>().HealthBarPrefab = EnemyHealthBar;
                GameObject healthBar = newObje.GetComponent<EnemyHealthController>().CreateHealthBar();
                newObje.GetComponent<EnemyMoveControl>().HealthBar = healthBar;
                newObje.GetComponent<EnemyMoveControl>().WaveControl = WaveControl;
                newObje.GetComponent<EnemyMoveControl>().WaveIndex = _waveIndex;
                newObje.GetComponent<EnemyHealthController>().SetHealthBarPosition(healthBar, newObje.transform);
                newObje.GetComponent<EnemyHealthController>().Health = enemyObje.Health;
                newObje.GetComponent<EnemyHealthController>().Reward = enemyObje.Reward;
                newObje.GetComponent<EnemyMoveControl>().SetPath(LevelControl.SplineComputer, item);
                EnemyControl.Enemies.Add(newObje);
                yield return new WaitForSeconds(0.2f);
            }
        }

        _waveIndex++;
        CanvasController.Instance.UpdateWaveText(_waveIndex);
    }
}
