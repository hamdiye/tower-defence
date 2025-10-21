using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Dreamteck.Splines;


public class EnemyMoveControl : MonoBehaviour
{
    [HideInInspector]
    public LevelControl LevelControl;
    [HideInInspector]
    public SplineComputer SplineComputer;
    [HideInInspector]
    public float Speed;
    public int Damage;
    public WaveControl WaveControl;
    public int WaveIndex;
    public GameObject HealthBar;


    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetPath(SplineComputer SplineComputer, int index)
    {
        SplineFollower follower = GetComponent<SplineFollower>();
        follower.spline = SplineComputer;
        follower.followSpeed = Speed;
        follower.motion.offset = new Vector3(Random.Range(-0.5f, 0.5f), 0, 0);
        follower.onEndReached += EndPointControl;
        follower.onMotionApplied += OnMove;
        // GetComponent<EnemyAnimationControl>().WalkAnimation(true);

    }
    public void OnMove()
    {
        GetComponent<EnemyHealthController>().SetHealthBarPosition(HealthBar, gameObject.transform);
    }

    public void EndPointControl(double value)
    {
        LevelControl.UpdateMapHealth(Damage);
        DestroyEnemy();
    }

    public void LevelCompleteControl()
    {
        if (EnemyControl.Enemies.Count == 0 &&
            WaveControl.WaveDatas.Count == (WaveIndex + 1) &&
            LevelControl.Health > 0)
        {
            LevelManager.Instance.LevelComplete();
        }
    }
    public void DestroyEnemy()
    {
        EnemyControl.Enemies.Remove(gameObject);
        Destroy(gameObject);
        Destroy(HealthBar);
        LevelCompleteControl();
    }
}
