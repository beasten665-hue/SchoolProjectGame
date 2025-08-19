/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeEnemy : Enemy
{
    [SerializeField] public GameObject player;

    [SerializeField] private GameObject sporesPrefab;
    [SerializeField] private float backUpDuration;
    [SerializeField] private float backUpSpeed;
    [SerializeField] private float coolDown;
    [SerializeField] private float arcHeight;

    private Rigidbody2D treeEnemyRb;

    public float maxDistance = 15f;


    private float stateTimer = 0f;

    private bool isBackingUp = false;
    private bool hasShot = false;


    public enum State 
    {
        Idle,
        Moving,
        BackingUp,
        Shooting
    }

    private State currentState;

    private void Awake() 
    {
        treeEnemyRb = GetComponent<Rigidbody2D>();
       
        //Auto find the player object in the heiarchy
        if (player == null) 
        {   
            //Store the Player if found in a variable
            var p = GameObject.FindGameObjectWithTag("Player");

            //if found player = p else.
            if(p != null) player = p;
            else Debug.LogError("[TreeEnemy] No GameObject tagged 'Player' found.");
        }

        ChangeState(State.Idle);

    }

    void Update() 
    {
        switch (currentState) 
        {
            case State.Idle:
                StartCoroutine(IdleUpdate());
                break;

            case State.Moving:
                StartCoroutine(MoveUpdate());
                break;

            case State.BackingUp:
                StartCoroutine(BackingUpUpdate());
                break;

            case State.Shooting:
                StartCoroutine(ShootingUpdate());
                break;
*//*
            case State.Dead:
                DeadUpdate();
                break;*//*
        }
    }

    private void ChangeState(State newState) 
    {
        currentState = newState;
        Debug.Log("Change to state: " + newState);
    }

    IEnumerator IdleUpdate() 
    {
        moveSpeed = 0f;
        yield return new WaitForSeconds(2f);
        ChangeState(State.Moving);
    }

    IEnumerator MoveUpdate()
    {
        Move();
        yield return null; 
    }

    IEnumerator BackingUpUpdate()
    {

        KeepDistance();
        yield return null;

    }

    IEnumerator ShootingUpdate() 
    {

        yield return new WaitForSeconds(2f);
        Attack();
        
    }

    IEnumerator AttackCoolDown() 
    {
        yield return new WaitForSeconds(5f);
        hasShot = false;
    }
 


    public override void Move() 
    {
        //Set move speed
        moveSpeed = 2f;

        // Determine horizontal direction toward the player (-1 = left, 1 = right)
        float dirX = Mathf.Sign(player.transform.position.x - treeEnemyRb.position.x);

        // Keep vertical velocity for gravity, change only horizontal direction
        treeEnemyRb.velocity = new Vector2(dirX * moveSpeed, treeEnemyRb.velocity.y);

        float distance = Vector2.Distance(player.transform.position, treeEnemyRb.position);

        if (!isBackingUp && distance < maxDistance)
        {

            Debug.Log("Groot is moving into place");
            isBackingUp = true;
            ChangeState(State.BackingUp);

        }


    }

    private void KeepDistance()
    {

        if (isBackingUp) 
        {
            stateTimer += Time.deltaTime;

            Vector2 away = ((Vector2)treeEnemyRb.position - (Vector2)player.transform.position).normalized;

            treeEnemyRb.velocity = new Vector2(away.x * backUpSpeed, treeEnemyRb.velocity.y);

            // Stop after duration
            if (stateTimer >= backUpDuration)
            {
                isBackingUp = false;
                ChangeState(State.Shooting);
            }
        }


    }

    private void Attack()
    {
       

        // If already fired a shot and cooldown hasn't finished, skip
        if (hasShot) return;

        // If there's no prefab assigned in the Inspector, skip
        if (sporesPrefab == null) return;

        // Mark that we've fired so we don't shoot again until cooldown resets
        hasShot = true;

        float distance = Vector2.Distance(player.transform.position, treeEnemyRb.position);
       
        Debug.Log("Launching spores");

        //  Extra null check for safety before instantiating
        if (sporesPrefab != null)
        {
            // Create a copy of the spores prefab at enemy's position with no rotation
            GameObject spores = Instantiate(sporesPrefab, transform.position, Quaternion.identity);

            //  Try to get its Rigidbody2D so we can apply velocity and gravity
            if (spores.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            {
                rb.gravityScale = 1f;

                Vector2 start = transform.position;
                Vector2 target = player.transform.position;

                float g = Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale;

                float arcHeight = 5f; // tweak: how much higher than the higher point

                // Pick apex above the higher of start/target
                float highestY = Mathf.Max(start.y, target.y);
                float apexY = highestY + arcHeight;

                // Guard: ensure apex is above start
                if (apexY <= start.y + 0.01f) apexY = start.y + 0.01f;

                // Vertical launch speed to reach apex (v at apex = 0)
                float vy_up = Mathf.Sqrt(2f * g * (apexY - start.y));
                float t_up = vy_up / g;

                // Time to fall from apex to target (start v=0 at apex)
                float drop = Mathf.Max(0.0001f, apexY - target.y);
                float t_down = Mathf.Sqrt(2f * drop / g);

                float T = t_up + t_down;               // total flight time
                float vx = (target.x - start.x) / T;   // horizontal speed to land at target

                rb.velocity = new Vector2(vx, vy_up);  // set initial velocity
            }
        }

        // Start cooldown timer before another shot can be fired
        StartCoroutine(AttackCoolDown());
        ChangeState(State.Moving);
        
    }




}
*/