using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "EnemyData/EnemyDataSO", order = 1)]
public class EnemyData_SO : ScriptableObject
{
    public List<Enemy> EnemyDatas;
}
