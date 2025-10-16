using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TowerType { Archer, Slow, Turret, Cannon, Magic }
[System.Serializable]

public class Tower
{
    public TowerType TowerType;
    public Sprite image;
    public int price;
    public int damage;
    public float attackCooldown;
    public float range;
    public GameObject Prefabs;
    public GameObject BulletPrefab;
}
