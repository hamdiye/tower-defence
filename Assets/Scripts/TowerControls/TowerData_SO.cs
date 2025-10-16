using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "TowerData", menuName = "TowerData/TowerDataSO", order = 1)]
public class TowerData_SO : ScriptableObject
{
    public List<Tower> TowerDatas;
}
