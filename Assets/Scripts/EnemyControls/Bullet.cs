using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Tower tower;
    public GameObject enemy;
    public GameObject impactEffect;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (enemy != null)
        {
            transform.LookAt(enemy.transform);
            transform.Translate(Vector3.forward * 10f * Time.deltaTime);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Collided(EnemyHealthController enemyHealthController)
    {
        List<GameObject> CollidedEnemies = new List<GameObject>();
        if (tower.TowerType == TowerType.Cannon)
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
            foreach (GameObject enemy in EnemyControl.Enemies)
            {
                if (enemy != null)
                {
                    if (Vector3.Distance(gameObject.transform.position, enemy.transform.position) < 1f)
                    {
                        CollidedEnemies.Add(enemy);
                    }
                }
            }

        }
        else
        {
            CollidedEnemies.Add(enemy);
        }
        for (int i = 0; i < CollidedEnemies.Count; i++)
        {
            enemy.GetComponent<EnemyHealthController>().UpdateHealth(tower.damage);
        }
        Destroy(gameObject);
    }
}
