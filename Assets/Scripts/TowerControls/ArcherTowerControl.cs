using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ArcherTowerControl : TowerBase
{
    public Transform gun;
    public Transform bulletPoint;
    private float shootTimer = 0f;
    // Start is called before the first frame update
    protected override void Start()
    {
        tower = towerData_SO.TowerDatas.Where(t => t.TowerType == TowerType.Archer).FirstOrDefault();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
    }

    protected override void Shoot(GameObject enemy)
    {
        shootTimer += Time.deltaTime;
        if (shootTimer > tower.attackCooldown)
        {
            gun.LookAt(enemy.transform);
            CreateBullet(enemy, bulletPoint);
            shootTimer = 0f;
        }
    }
}
