using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
 * Every child class inherits from this class adding their
 * own custom states based on the type of enemy.
 */
public abstract class AbstractEnemy : MonoBehaviour
{
    public string enemyName;
    public float maxHealth;
    public float moveSpeed;
    public float damage;

    public Transform player;

    protected bool isIdle;

    protected BaseState currentState;


    public void Init(string enemyName,
                        float maxHealth,
                        float moveSpeed,
                        float damage) 
    {
        this.enemyName = enemyName;
        this.maxHealth = maxHealth;
        this.moveSpeed = moveSpeed; 
        this.damage = damage;  
    }


    public enum BaseState
    {
        Idle,
        Move,
        Attack
    }

    // Awake is called when the object is first created
    protected virtual void Awake()
    {
        // Try to find the player in the scene by tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogWarning($"{gameObject.name} could not find Player in Awake()");
        }
    }


    // Start is called before the first frame update
    protected virtual void Start()
    {
        ChangeState(BaseState.Idle);

    }

    protected virtual void FixedUpdate() 
    { 
        Tick(currentState); 
    }

    //Shared basic FSM states that can be accesed by the sub-classes
    public virtual void ChangeState(BaseState newState)
    {
        switch (currentState)
        {
            case BaseState.Idle: ExitIdle(); break;
            case BaseState.Move: ExitMove(); break;
            case BaseState.Attack: ExitAttack(); break;
        }

        currentState = newState;
        Debug.Log("Changing States to : " + currentState);

        switch (currentState)
        {
            case BaseState.Idle: EnterIdle(); break;
            case BaseState.Move: EnterMove(); break;
            case BaseState.Attack: EnterAttack(); break;

        }
    }

    //THIS GOES IN UPDATE AND IS CALLED EVERY FRAME TO UPDATE
    //THE STATE OF THE CHILD CLASS
    protected void Tick(BaseState currentState) 
    {
        switch (currentState) 
        {
            case BaseState.Idle: UpdateIdle(); break;
            case BaseState.Move: UpdateMove(); break;
            case BaseState.Attack: UpdateAttack(); break;
        }

        UpdateCustom();
    }

    /*
     * IN ABSTRACT CLASSES THE OVER RIDE FUNCITONS 
     * MUST BE MARKED ABSTRACT
     */

  
    protected abstract void EnterIdle();
    protected abstract void UpdateIdle();
    protected abstract void ExitIdle();

    protected abstract void EnterMove();
    protected abstract void UpdateMove();
    protected abstract void ExitMove();

    protected abstract void EnterAttack();
    protected abstract void UpdateAttack();
    protected abstract void ExitAttack();


 
    protected abstract void UpdateCustom();

    protected virtual void ExitCustom() { }


    protected abstract IEnumerator IdleRoutine();
    protected abstract IEnumerator MoveRoutine();
   
}



    

