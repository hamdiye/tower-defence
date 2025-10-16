using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveControl : MonoBehaviour
{
    public List<WaveData> WaveDatas;
}

[System.Serializable]
public class WaveData
{
    public List<WaveEnemyData> WaveEnemies;
}

[System.Serializable]
public class WaveEnemyData
{
    public EnemyType EnemyType;
    public EnemySize EnemySize;
    public int EnemyCount;

}