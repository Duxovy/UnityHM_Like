using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    Rigidbody2D rb;
    public enum EnemyState
    {
        NoThreat,
        Attack
    }
    [Header("Settings")]
    public EnemyState currentState = EnemyState.NoThreat;
    public Transform player;
    public float detectionDistance, speed;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        switch(currentState)
        {
            case EnemyState.NoThreat:
                NoThreatState();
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
        if(distanceToPlayer > detectionDistance) return;
        Vector2 lookingForward = transform.up;
        Vector2 vectorToPlayer = (player.position - transform.position).normalized;
        float angle = Vector2.Angle(lookingForward, vectorToPlayer);
        if(distanceToPlayer <= detectionDistance)
        {
            currentState = EnemyState.Attack;
        }
        float currentDetectionDistance = 0f;
        if(angle <= 45f)
        {
            currentDetectionDistance = detectionDistance;
        }
        else if(angle <= 90f)
        {
            currentDetectionDistance = detectionDistance/2f;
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
    void AttackState()
    {
        if(Vector2.Distance(transform.position, player.position) > detectionDistance)
        {
            currentState = EnemyState.NoThreat;
        }
        Vector2 moveDirection = (player.position - transform.position);
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        rb.rotation = angle - 90f;
        rb.linearVelocity = moveDirection.normalized * speed;
    }
}
