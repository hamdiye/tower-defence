using System.Collections;
using System.Collections.Generic;
using Dreamteck.Splines;
using UnityEngine;

public enum EnemySize{Small, Medium, Big}
[System.Serializable]
public class Enemy
{
    public EnemyType EnemyType;
    public EnemySize Size;
    public GameObject Prefabs;
    public int Health;
    public float Speed = 2f;
    public float Reward;
    public int Damage;

}
