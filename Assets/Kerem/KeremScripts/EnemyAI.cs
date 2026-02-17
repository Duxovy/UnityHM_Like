using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public class EnemyAI : MonoBehaviour
{
    Rigidbody2D rb;
    public enum EnemyState
    {
        NoThreat,
        SomeSuspicion,
        HighSuspicion,
        Attack
    }
    [Header("Settings")]
    public EnemyState currentState = EnemyState.NoThreat;
    NavMeshAgent agent;
    public InputActionReference crouchRef, moveRef;
    public Transform player;
    public Rigidbody2D playerRB;
    public float detectionDistance, speed;
    public LayerMask wall;
    bool isPlayerCrouching, isMoving;
    Vector2 vectorToPlayer, lastKnownLocation;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        isMoving = playerRB.linearVelocity.magnitude > 1;
        if(crouchRef.action.WasPressedThisFrame())
        {
            if(isPlayerCrouching == true)
            {
                isPlayerCrouching = false;
            }
            if(isPlayerCrouching == false)
            {
                isPlayerCrouching = true;
            }
        }
        switch(currentState)
        {
            case EnemyState.NoThreat:
                NoThreatState();
                break;
            case EnemyState.SomeSuspicion:
                SomeSuspicionState();
                break;
            case EnemyState.HighSuspicion:
                HighSuspicionState();
                break;
            case EnemyState.Attack:
                AttackState();
                break;
        }
    }
    void NoThreatState()
    {
        rb.linearVelocity = Vector2.zero;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if(distanceToPlayer > detectionDistance)
        {
            return;
        }
        Vector2 lookingForward = transform.up;
        vectorToPlayer = (player.position - transform.position).normalized;
        float angle = Vector2.Angle(lookingForward, vectorToPlayer);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, vectorToPlayer, distanceToPlayer, wall);
        float currentDetectionDistance = 0f;
        bool IsThereWall = hit.collider != null;
        if(IsThereWall)
        {
            if(!isPlayerCrouching && isMoving && distanceToPlayer <= detectionDistance/4f)
            {
                lastKnownLocation = player.position;
                currentState = EnemyState.HighSuspicion;
            }
            Debug.Log("There is a wall");
        }
        else
        {
            if(angle <= 45f)
            {
                currentDetectionDistance = detectionDistance;
            }
            else if(angle <= 90f)
            {
                currentDetectionDistance = detectionDistance/2f;
            }
            else if(isPlayerCrouching)
            {
                if(distanceToPlayer <= detectionDistance/4f)
                {
                    currentState = EnemyState.SomeSuspicion;
                }
            }
            else
            {
                currentDetectionDistance = detectionDistance/3f;
            }
            if(distanceToPlayer <= currentDetectionDistance)
            {
                currentState = EnemyState.Attack;
            }
        }
    }
    void SomeSuspicionState()
    {
        float angle = Mathf.Atan2(vectorToPlayer.y, vectorToPlayer.x) * Mathf.Rad2Deg;
        rb.rotation = angle - 90f;
        rb.linearVelocity = Vector2.zero;
    }
    void HighSuspicionState()
    {
        agent.SetDestination(lastKnownLocation);
    }
    void AttackState()
    {
        if(Vector2.Distance(transform.position, player.position) > detectionDistance)
        {
            currentState = EnemyState.NoThreat;
        }
        agent.SetDestination(player.position);
        // Vector2 moveDirection = (player.position - transform.position);
        // float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        // rb.rotation = angle - 90f;
        // rb.linearVelocity = moveDirection.normalized * speed;
    }
}
