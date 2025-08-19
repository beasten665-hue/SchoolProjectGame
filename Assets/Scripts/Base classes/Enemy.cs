using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyName;
    public float health;
    public float moveSpeed;
    public float damage;



    public void Init(string enemyName,
                        float health,
                        float moveSpeed,
                        float damage)

    {
        this.enemyName = enemyName;
        this.health = health;
        this.moveSpeed = moveSpeed;
        this.damage = damage;

    }

    public void TakeDamge(float amount)
    {
        health -= amount;
        Debug.Log(enemyName + "took" + amount + "damage. Remaining: " + health);

        if (health <= 0) Die();
    }

    protected void Die()
    {
        Debug.Log(enemyName + " has been killed!");
        Destroy(gameObject);
    }

    //**************
    //IDLE FUNCTIONS
    //**************
    public virtual void EnterIdleState()
    {

    }

    public virtual void UpdateIdleState()
    {

    }

    public virtual void ExitIdleState()
    {

    }

    //**************
    //MOVE FUNCTIONS
    //**************

    public virtual void EnterMoveState()
    {
        //Set movement animations, maybe calculate path or direction toward player.
    }

    public virtual void UpdateMoveState()
    {
        //Move toward target. Check if it’s time to shoot or return to idle.
    }

    public virtual void ExitMoveState()
    {
        //Stop movement, reset velocity or movement flags.
    }

    //**************
    //ATTACK FUNCTIONS
    //**************

    public virtual void EnterAttackState()
    {
        //Play shoot animation, prepare to fire(spawn projectile).
    }

    public virtual void UpdateAttackState()
    {
        //Wait for animation or cooldown.After shooting, decide next state.
    }

    public virtual void ExitAttackState()
    {
        //Reset shooting cooldowns, stop shoot animation..
    }

    public virtual void Move()
    {

    }

}
