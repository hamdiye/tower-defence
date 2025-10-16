using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class TowerBase : MonoBehaviour
{
    public Tower tower;
    public GameObject TowerRange;
    [SerializeField]
    protected TowerData_SO towerData_SO;
    // Start is called before the first frame update
    protected virtual void Start()
    {
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (EnemyControl.Enemies.Count > 0)
        {
            for (int i = 0; i < EnemyControl.Enemies.Count; i++)
            {
                GameObject enemy = EnemyControl.Enemies[i];
                if (isEnemyInRange(transform.position, enemy.transform.position))
                {
                    Shoot(enemy);
                }
            }
        }
    }

    protected bool isEnemyInRange(Vector3 towerLocation, Vector3 enemyLocation)
    {
        return tower.range > Vector3.Distance(towerLocation, enemyLocation);
    }

    protected void CreateBullet(GameObject enemy, Transform gun)
    {
        GameObject bulletObj = Instantiate(tower.BulletPrefab);
        bulletObj.transform.position = gun.position;
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        bullet.enemy = enemy;
        bullet.tower = tower;
    }
    protected abstract void Shoot(GameObject enemy);

}
