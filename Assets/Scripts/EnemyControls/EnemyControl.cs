using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyType { Spike, Fishguard, Imp, Treestor, Wedger, Nosedman, Catcher, Knight, Monkeydong, Pitboy }

public class EnemyControl : MonoBehaviour
{
    public List<Enemy> EnemyPrefabs;

    public static List<GameObject> Enemies = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
}
