using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* IDLE STATE --> STAYS IDLE
 * 
 * MOVE STATE --> MOVES BACK AND FORTH NEVER GETTING TO CLOSE THE PLAYER
 * 
 * ATTACK STATE --> IF THE PLAYER IS IN RANGE DO A BITE STRIKE, IF THE PLAYER IS FAR SHOOT FIREBALL
 *                  
 *                  FLAGS: playareInRange 
 *                  
 * SPECIAL STATE --> IF THE HELL HOUND IS CLOSE TO PLAYER AND BLOCKING THE LINE OF SIGHT 
 *                   SHOOT A BIG FIREBALL FOR THE HELL HOUND TO ABOSRB
 *                  
 *                   FLAGS: hellHoundNearPlayer , lineOfSight
 */
public class Mekong : AbstractEnemy
{
 
    private Rigidbody2D mekongRb;

    private Coroutine moveRoutineRef;
    private Coroutine runAwayRef;
    private Coroutine idleRoutineRef;
    private Coroutine attackRoutineRef;

    private bool tooClose = false;
    private bool isMoving = false;
    private bool hasMoved = false;
    private bool hasAttack = false;

    public enum MekongState 
    {
        Idle,
        Move,
        Attack,
        Asist

    }

    private MekongState mekongState;

    protected override void Start()
    {
        base.Start();// Runs this in the base -> ChangeState(BaseState.Idle);
        mekongRb = GetComponent<Rigidbody2D>();

        mekongState = MekongState.Idle;
    }


/*// Update is called once per frame
void FixedUpdate()
{

}
*/
/// <summary>
/// The Logic in this function refers back to the Base class switch called
/// ChangeState(BaseState newState). If the newState is not the asist state
/// then by default is refers back to the Base class states.
/// 
/// No need to call the base class changeState() directly, this will handle
/// the state changes
/// </summary>
/// <param name="newState"></param>

    public void ChangeState(MekongState newState) 
    {
        //Exit logic 
        switch (mekongState) 
        {
            case MekongState.Asist: ExitAsist(); break;
            default: base.ChangeState((BaseState)newState); break;
        }

        mekongState = newState;

        //EnterLogic
        switch (mekongState) 
        {
            case MekongState.Asist: EnterAsist(); break;
            default: base.ChangeState((BaseState)newState); break;

        }
    }

    // Base state implementations
    protected override void EnterIdle() 
    {
        isIdle = true;
        //Debug.Log("1) :  Mekong Entering Idle"); 

        if (hasMoved == true) { ChangeState(BaseState.Attack); return; }

        if (idleRoutineRef != null) { StopCoroutine(idleRoutineRef); idleRoutineRef = null; }

        idleRoutineRef = StartCoroutine(IdleRoutine());


    }

    protected override void UpdateIdle() 
    {
       
    }

    protected override void ExitIdle() 
    {
        hasMoved = false;
       // Debug.Log("4) :  Mekong Exting Idle");
    }

    protected override void EnterMove() 
    {
        tooClose = false;
        isMoving = true;
        //Debug.Log("5) : Mekong Entering Moving");

        if (moveRoutineRef == null)
            moveRoutineRef = StartCoroutine(MoveRoutine()); // enumerator form


    }

    protected override void UpdateMove()
    { 
        /* WHAT IF THE PLAYER IS MOVING AROUND AND THEN THIS GET TRIGGERED?
         * WE NEED TO HAVE A FLAG CALLED "isMoving" SO THAT WE CAN MAKE SURE THAT WHEN THE ENEMY 
         * RUNS AWAY IT CONTINUES RUN AWAY AND IS UNINTERRUPTED.
         */

        float currentDistance = Vector2.Distance(player.position, mekongRb.position);

        if (currentDistance < 10f && isMoving == true && tooClose == false)
        {
            Debug.Log("Mekong is to close");
            tooClose = true;

            // stop MoveRoutine exactly once
            if (moveRoutineRef != null)
            {
                StopCoroutine(moveRoutineRef);
                moveRoutineRef = null;
            }

            // start RunAway only once
            if (runAwayRef == null)
                runAwayRef = StartCoroutine(RunAway(currentDistance));
        }

        if (currentDistance > 10f && tooClose == true)
        {
            tooClose = false;
        }

    }

    protected override void ExitMove() 
    {
        isMoving = false;
        hasMoved = true;
        //Debug.Log("8) : Mekong Exting Moving");

        if (moveRoutineRef != null)
        {
            StopCoroutine(moveRoutineRef);
            moveRoutineRef = null; // <-- keep this too
        }

        if (runAwayRef != null)
        {
            StopCoroutine(runAwayRef);
            runAwayRef = null;
        }
    }

    protected override void EnterAttack() 
    {
        hasAttack = true;
        Debug.Log("Mekong Entering Attack state");

        if (attackRoutineRef != null) { StopCoroutine(attackRoutineRef); attackRoutineRef = null;  }

        attackRoutineRef = StartCoroutine(AttackRoutine());

        
    }

    protected override void UpdateAttack() 
    {

    }

    protected override void ExitAttack() 
    {
        hasAttack = false;
        hasMoved = false;
        isIdle = true;
    }

    protected override void UpdateCustom() 
    {
        if (mekongState == MekongState.Asist) 
        {
            UpdateAsist();
        }
    }
    // Custom state methods
    private void EnterAsist()
    {
       
        Debug.Log("Makong Asisting"); 
    }

    private void UpdateAsist() 
    {

    }
    private void ExitAsist() 
    {
        
    }

    protected override IEnumerator IdleRoutine() 
    {
       // Debug.Log("2) : Mekong Idling for 2 seconds");
        yield return new WaitForSeconds(2f);
        Debug.Log("3) : Mekong IdleState finished");
        yield return new WaitForSeconds(2f);
        idleRoutineRef = null;

        ChangeState(BaseState.Move);

    }
    
    protected override IEnumerator MoveRoutine()
    {

        /*
         * NEEDED -> IF THE ENEMY IS OUT OF THE CAMERAS VIEW MAKE HIM MOVE TOWARD THE PLAYER.
         */
        float moveRightDuration = Random.Range(0f,3f);
        float moveLeftDuration = Random.Range(0f, 3f);
        
        float elapsed = 0f;

       // Debug.Log("6) : Mekong Moving into position");

        while (elapsed < moveRightDuration)
        {
            float distance = Vector2.Distance(player.position, mekongRb.position);

            Vector2 towardsPlayer = ((Vector2)player.transform.position - mekongRb.position).normalized;
            mekongRb.MovePosition(mekongRb.position + towardsPlayer * moveSpeed * Time.fixedDeltaTime);
            elapsed += Time.deltaTime;

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < moveLeftDuration)
        {
            float distance = Vector2.Distance(player.position, mekongRb.position);
            Vector2 awayFromPlayer = (mekongRb.position - (Vector2)player.position).normalized;
            mekongRb.MovePosition(mekongRb.position + awayFromPlayer * moveSpeed * Time.fixedDeltaTime);
            elapsed += Time.deltaTime;

            yield return null;
        }

        Debug.Log("7) : Mekong MovingState finished");
        yield return new WaitForSeconds(3f);

        moveRoutineRef = null;
       
        ChangeState(BaseState.Idle);
        
           
    }

    private IEnumerator RunAway(float distance) 
    {

        float duration = Random.Range(4f, 5f);
        float elapsed = 0f;

        Debug.Log("Mekong is currently running away");

        // Check horizontal relationship
        float direction = mekongRb.position.x < player.position.x ? -1f : 1f;

        while (elapsed < duration)
        {
            // Move strictly left or right
            Vector2 runDirection = new Vector2(direction, 0f).normalized;

            mekongRb.MovePosition(mekongRb.position + runDirection * moveSpeed * Time.fixedDeltaTime);

            elapsed += Time.deltaTime;
            yield return null;
        }

        runAwayRef = null;
        ChangeState(BaseState.Idle);
    }

    private IEnumerator AttackRoutine() 
    {
       
        yield return new WaitForSeconds(3f);
     
        if (hasMoved == false &&  isIdle == true && hasAttack == true)
        {
            Debug.Log("Mekong Finished attack state ");
        }
        
        yield return new WaitForSeconds(3f);

        ChangeState(BaseState.Idle);



    }




}


