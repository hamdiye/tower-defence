using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthController : MonoBehaviour
{
    [HideInInspector]
    public int Health;
    public GameObject HealthBarPrefab;
    public float Reward;
    GameObject healthBar;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void SetHealthBarPosition(GameObject bar, Transform enemy)
    {
        Vector3 worldOffset = enemy.position + Vector3.up * 1.5f;
        Vector3 pos = UnityEngine.Camera.main.WorldToScreenPoint(worldOffset);
        bar.transform.position = pos;
    }
    public GameObject CreateHealthBar()
    {
        healthBar = Instantiate(HealthBarPrefab, CanvasController.Instance.transform);
        return healthBar;
    }
    public void UpdateHealth(int damage)
    {
        Health -= damage;
        CanvasController.Instance.EnemyHealthUIUpdate(Health, healthBar);
        if (Health <= 0)
        {
            gameObject.GetComponent<EnemyMoveControl>().DestroyEnemy();
            CoinController.Instance.UpdateCoin(0, Reward);
            return;
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Bullet"))
        {
            other.gameObject.GetComponent<Bullet>().Collided(this);
        }
    }
}
