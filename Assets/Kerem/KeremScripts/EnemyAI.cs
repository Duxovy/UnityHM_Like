using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public class EnemyAI : MonoBehaviour
{
    Rigidbody2D rb;
    public enum EnemyState
    {
        NoThreat,
        LittleSuspicion,
        HighSuspicion,
        LookingAround,
        Attack
    }
    [Header("Settings")]
    public EnemyState currentState = EnemyState.NoThreat;
    NavMeshAgent agent;
    public InputActionReference crouchRef, moveRef;
    public Transform player;
    public Rigidbody2D playerRB;
    public LayerMask wall;
    public float detectionDistance, speed, SuspicionTime, lookingAroundTime, lookingAroundSpeed;
    float SuspicionTimer = 0f;
    float lookingAroundTimer = 0f;
    bool bIsPlayerCrouching, bIsMoving, bIsThereWall;
    Vector2 vectorToPlayer, lastKnownLocation;
    float angleToPlayer, distanceToPlayer, startingAngle;
    [SerializeField] float rotationSpeed;
    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public Transform weaponHolder;
    public GameObject heldWeapon;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
    if (playerObj != null)
    {
        player = playerObj.transform;
        playerRB = playerObj.GetComponent<Rigidbody2D>();
    }
    }
    void Update()
    {
        bIsMoving = playerRB.linearVelocity.magnitude > 1;
        distanceToPlayer = Vector2.Distance(transform.position, player.position);
        IsThereWall();
        AngleToPlayer();
        if(crouchRef.action.WasPressedThisFrame())
        {
            if(bIsPlayerCrouching == true)
            {
                bIsPlayerCrouching = false;
            }
            else
            {
                bIsPlayerCrouching = true;
            }
        }
        switch(currentState)
        {
            case EnemyState.NoThreat:
                NoThreatState();
                break;
            case EnemyState.LittleSuspicion:
                LittleSuspicionState();
                break;
            case EnemyState.HighSuspicion:
                HighSuspicionState();
                break;
            case EnemyState.LookingAround:
                LookingAroundState();
                break;
            case EnemyState.Attack:
                AttackState();
                break;
        }
        if (weaponHolder != null&& heldWeapon!=null)
        {
            weaponHolder.localRotation = Quaternion.Euler(0, 0, 285f);
            heldWeapon.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        
        if (distanceToPlayer <= attackRange)
        {
            if (heldWeapon != null)
            {
                Melee meleeScript = heldWeapon.GetComponent<Melee>();
                if (meleeScript != null)
                {
                    meleeScript.Attacking();
                }
            }
        }
    }
    void NoThreatState()
    {
        rb.linearVelocity = Vector2.zero;
        if(distanceToPlayer > detectionDistance)
        {
            return;
        }
        float currentDetectionDistance = 0f;
        if(bIsThereWall)
        {
            if(!bIsPlayerCrouching && bIsMoving && distanceToPlayer <= detectionDistance/4f)
            {
                lastKnownLocation = player.position;
                currentState = EnemyState.HighSuspicion;
            }
        }
        else
        {
            if(angleToPlayer <= 45f)
            {
                currentDetectionDistance = detectionDistance;
            }
            else if(angleToPlayer <= 90f)
            {
                currentDetectionDistance = detectionDistance/2f;
            }
            else if(bIsPlayerCrouching)
            {
                if(distanceToPlayer <= detectionDistance/3f)
                {
                    currentState = EnemyState.LittleSuspicion;
                }
            }
            else
            {
                currentDetectionDistance = detectionDistance/2.5f;
            }
            if(distanceToPlayer <= currentDetectionDistance)
            {
                currentState = EnemyState.Attack;
            }
        }
    }
    void LittleSuspicionState()
    {
        SuspicionTimer += Time.deltaTime;
        if(SuspicionTimer >= SuspicionTime)
        {
            SuspicionTimer = 0f;
            currentState = EnemyState.NoThreat;
        }
        rb.linearVelocity = Vector2.zero;
        float currentDetectionDistance = 0f;
        if(!bIsThereWall)
        {
            float lastAngle = Mathf.Atan2(vectorToPlayer.y, vectorToPlayer.x) * Mathf.Rad2Deg;
            float targetAngle = lastAngle - 90f;
            float nextAngle = Mathf.LerpAngle(rb.rotation, targetAngle, Time.fixedDeltaTime * rotationSpeed);
            rb.MoveRotation(nextAngle);
            if(angleToPlayer <= 45f)
            {
                currentDetectionDistance = detectionDistance/2f;
            }
        }
        else
        {
            if(!bIsPlayerCrouching && bIsMoving && distanceToPlayer <= detectionDistance/4f)
            {
                lastKnownLocation = player.position;
                currentState = EnemyState.HighSuspicion;
            }
        }
        if(distanceToPlayer <= currentDetectionDistance)
        {
            currentState = EnemyState.Attack;
        }
    }
    void HighSuspicionState()
    {
        agent.SetDestination(lastKnownLocation);
        transform.rotation = Quaternion.Euler(0, 0, (Mathf.Atan2(agent.velocity.y, agent.velocity.x) * Mathf.Rad2Deg) - 90f);
        Vector3 PositionPlayer = lastKnownLocation;
        if(!bIsThereWall && angleToPlayer <= 90f && distanceToPlayer <= detectionDistance)
        {
            currentState = EnemyState.Attack;
        }
        else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            agent.ResetPath();
            lookingAroundTimer = 0f;
            startingAngle = transform.eulerAngles.z;
            currentState = EnemyState.LookingAround;
        }
    }
    void AttackState()
    {
        if(Vector2.Distance(transform.position, player.position) > detectionDistance)
        {
            currentState = EnemyState.NoThreat;
        }
        Vector2 moveDirection = player.position - transform.position;
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        rb.rotation = angle - 90f;
        agent.SetDestination(player.position);
    }
    void LookingAroundState()
    {
        lookingAroundTimer += Time.deltaTime;
        float rotationAngle = Mathf.Sin(lookingAroundTimer * lookingAroundSpeed) * 45f;
        transform.rotation = Quaternion.Euler(0, 0, startingAngle + rotationAngle);
        if(!bIsThereWall && angleToPlayer <= 90f && distanceToPlayer <= detectionDistance)
        {
            currentState = EnemyState.Attack;
        }
        if(lookingAroundTimer >= lookingAroundTime)
        {
            currentState = EnemyState.NoThreat;
        }
    }
    void IsThereWall()
    {
        Vector2 lookingForward = transform.up;
        vectorToPlayer = (player.position - transform.position).normalized;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, vectorToPlayer, distanceToPlayer, wall);
        bIsThereWall = hit.collider != null;
    }
    void AngleToPlayer()
    {
        Vector2 lookingForward = transform.up;
        vectorToPlayer = (player.position - transform.position).normalized;
        angleToPlayer = Vector2.Angle(lookingForward, vectorToPlayer);
    }
}