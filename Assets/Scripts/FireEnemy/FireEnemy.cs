/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireEnemy : Enemy
{ *//*  
     * THE LAST THING I WAS WORKING ON WAS THE ATTACK PORTION OF THE FSM
     * THE ENEMY CAN NOW SHOOT FIREBALLS TOWRDS THE POSTION OF THE PLAYER
     * MAKE SURE YOU CHANGE THE STATE AFTER ATTACKING TO MOVING STATE WITH CORRECT FLAGS
     * 
*//*

    public GameObject player;
    public GameObject fireBallPrefab;

    private Rigidbody2D FireEnemyRb;
    private state currentState; //Declare variable to store the new state in 


    public float fireBallSpeed;
    public float fireBallLifeTime;
    public float explosionDistance;
    public float explosionRadius;


    private float stateTimer;
    private float endState = 2f;
    private bool isMoving = false;
    private bool hasMoved = false;
    private bool hasShot = false;


    public enum state
    {
        Idle,
        Move,
        Attack,
        Explode
    }
    public void Awake()
    {
        FireEnemyRb = GetComponent<Rigidbody2D>();

        //Auto find the player object in the heiarchy
        if (player == null)
        {
            //Store the Player if found in a variable
            var p = GameObject.FindGameObjectWithTag("Player");

            //if found player = p else.
            if (p != null) player = p;
            else Debug.LogError("[TreeEnemy] No GameObject tagged 'Player' found.");
        }

        EnterIdleState(); //Initialize the new state on awake
    }

    private void FixedUpdate()
    {
        //Make switch to go through each state
        switch (currentState)
        {
            case state.Idle:
                Debug.Log("Idle mode: FSM working");
                UpdateIdleState();
                break;
            case state.Move:
                Debug.Log("Move mode: FSM working");
                UpdateMoveState();
                break;
            case state.Attack:
                Debug.Log("Attack mode: FSM working");
                UpdateAttackState();
                break;
            case state.Explode:
                Debug.Log("Explosion mode: FSM working");
                UpdateExplosionState();
                break;


        }
    }
*//*
    Handles state transitions.
    Call the current state’s Exit function, 
    set the new state, 
    then call the new state’s Enter function*//*
   private void ChangeState(state newState)
    {

        switch (currentState)
        {
            case state.Idle: ExitIdleState(); break;
            case state.Move: ExitMoveState(); break;
            case state.Attack: ExitAttackState(); break;


        }

        Debug.Log("Changing states to: " + newState);
        currentState = newState;

        switch (currentState)
        {
            case state.Idle: EnterIdleState(); break;
            case state.Move: EnterMoveState(); break;
            case state.Attack: EnterAttackState(); break;
            case state.Explode: EnterExplosionState(); break;
        }
    }


    //**************
    //IDLE FUNCTIONS
    //**************

    //This function goes inside ChangeState();
    public override void EnterIdleState()
    {
        //Reset animations, stop movement, possibly start an idle timer.
        isMoving = false;
        Debug.Log("Entering Idle");
        StartCoroutine(IdleTimer());



    }

    //This goes in FixedUpdate(); , We also chagne state in here as well
    public override void UpdateIdleState()
    {
        //Check if conditions to move/shoot are met (player in range, timer expired).
        Debug.Log("We are in Idle Mode");

    }

    //This also goes inside ChangeState();
    public override void ExitIdleState()
    {
        //Cleanup before leaving idle (stop idle animations, reset variables if needed).
        Debug.Log("Exiting Idle mode");
    }

    //**************
    //MOVE FUNCTIONS
    //**************

    public override void EnterMoveState()
    {
        Debug.Log("Entering Move mode");
        stateTimer = 0f;
        isMoving = true;
    }

    public override void UpdateMoveState()
    {

        Debug.Log("FireEnemy is Moving");
        StartCoroutine(Moving());

        float distance = Vector2.Distance(player.transform.position, FireEnemyRb.transform.position);

        //Debug.Log("Distance from player: " + distance);

        if (distance < explosionDistance)
        {
            ChangeState(state.Explode);
        }


    }

    public override void ExitMoveState()
    {
        Debug.Log("Exiting Move mode");
        isMoving = false;
        hasMoved = true;

    }

    //****************
    //ATTACK FUNCTIONS
    //****************

    public override void EnterAttackState()
    {
        Debug.Log("Entering Attack State");
        hasShot = true;


    }

    public override void UpdateAttackState()
    {

        Debug.Log("FireEnemy is in Attack State");

        StartCoroutine(Attacking());

    }

    public override void ExitAttackState()
    {
        Debug.Log("Exiting Attack State");

    }

    //*******************
    //EXPLOSION FUNCTIONS
    //*******************

    private void EnterExplosionState()
    {
        Debug.Log("Entering Explode State");
        //Here we put the animation for the explosion state


    }

    private void UpdateExplosionState()
    {
        Debug.Log("Exploding...");
        StartCoroutine(Exploding());


    }

    private void ExitExplosionState()
    {

    }

    IEnumerator IdleTimer()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log("Idle timer Worked");

        if (hasMoved == true && isMoving == false)
        {
            Debug.Log("Lets prepare to Attack");
            ChangeState(state.Attack);
        }
        else
        {
            ChangeState(state.Move);
        }


    }

    IEnumerator Moving()
    {
        stateTimer += Time.deltaTime;

        if (stateTimer < endState && isMoving == true)
        {

            float dirX = Mathf.Sign(player.transform.position.x - FireEnemyRb.position.x);

            FireEnemyRb.velocity = new Vector2(dirX * moveSpeed, FireEnemyRb.velocity.y);
        }
        else
        {
            ChangeState(state.Idle);
        }


        yield return null;

    }

    IEnumerator Attacking()
    {
        if (hasShot == true && hasMoved == true)
        {
            GameObject fireBall = Instantiate(fireBallPrefab, FireEnemyRb.position, Quaternion.identity);

            Vector2 dir = (player.transform.position - FireEnemyRb.transform.position).normalized;

            if (fireBall.TryGetComponent<Rigidbody2D>(out var rb))
                rb.velocity = dir * fireBallSpeed;

            Debug.Log("FireBall launched");
            hasShot = false;
            hasMoved = false;
            StartCoroutine(DestroyFireBall(fireBall));

        }
        yield return null;
    }

    IEnumerator Exploding()
    {
        Debug.Log("Building up explosion...");

        yield return new WaitForSeconds(3f);

        Vector2 explosionPosition = transform.position;

        Collider2D[] hits = Physics2D.OverlapCircleAll(explosionPosition, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == this.gameObject) continue;

            if (hit.CompareTag("Enemy") || hit.CompareTag("Player") || hit.CompareTag("Destructible"))
            {
                Destroy(hit.gameObject);
            }

        }

        Debug.Log("Exploded");
        Destroy(gameObject);
    }

    IEnumerator DestroyFireBall(GameObject fireBall)
    {
        yield return new WaitForSeconds(3f);
        if (fireBall) Destroy(fireBall);

        if (isMoving == false && hasMoved == false)
        {
            ChangeState(state.Move);
        }
    }

    void onDrawingGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}
*/