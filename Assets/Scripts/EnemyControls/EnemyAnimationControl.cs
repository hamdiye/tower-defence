using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationControl : MonoBehaviour
{
    Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void WalkAnimation(bool isWalk)
    {
        anim.SetBool("isWalking", isWalk);
        anim.SetBool("isAttackRight", false);
        anim.SetBool("isAttackLeft", false);
    }

    public void AttackAnimation(bool isAttackRight, bool isAttackLeft)
    {
        anim.SetBool("isWalking", false);
        anim.SetBool("isAttackRight", isAttackRight);
        anim.SetBool("isAttackLeft", isAttackLeft);
    }

}
