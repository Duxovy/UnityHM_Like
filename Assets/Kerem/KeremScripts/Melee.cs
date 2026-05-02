using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class Melee : MonoBehaviour
{
    public InputActionReference attackRef;
    public float rightAngle, leftAngle, attackTime;
    bool attackingRight, isAttacking;
    Collider2D weaponCollider;
    Rigidbody2D rb;
    [HideInInspector] public GameObject wielder;
    void Awake()
    {
        weaponCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>(); 
    }
    void Update()
    {
        if(transform.parent != null)
        {
            wielder = transform.root.gameObject;
        }
        GunLocalTransform();
    }
    public void Attacking()
    {
        if(isAttacking)
        {
            return;
        }
        StartCoroutine(AttackAnimation());
    }
    IEnumerator AttackAnimation()
    {
        isAttacking = true;
        if(weaponCollider != null)
        {
            weaponCollider.enabled = true;
        }
        float startAngle = attackingRight ? leftAngle : rightAngle;
        float endAngle = attackingRight ? rightAngle : leftAngle;
        float timer = 0f;
        while(timer < attackTime)
        {
            timer += Time.deltaTime;
            float ratio = timer / attackTime;
            float currentAngle = Mathf.LerpAngle(startAngle, endAngle, ratio);
            transform.localRotation = Quaternion.Euler(0, 0, currentAngle);
            yield return null;
        }
        transform.localRotation = Quaternion.Euler(0, 0, endAngle);
        if(weaponCollider != null)
        {
            weaponCollider.enabled = false;
        }
        isAttacking = false;
        attackingRight = !attackingRight;
    }
    public void ResetWeaponState()
    {
        StopAllCoroutines();
        isAttacking = false;
        attackingRight = false;
        transform.localRotation = Quaternion.identity;
        
        if (weaponCollider != null) 
        {
            weaponCollider.enabled = false;
            weaponCollider.isTrigger = true;
        }
    }
    public void OnThrown()
    {
        StopAllCoroutines();
        isAttacking = false;
        if (weaponCollider != null) 
        {
            weaponCollider.enabled = true;
            weaponCollider.isTrigger = false;
        }
    }
    public void DealDamage(GameObject hitObject)
    {
        if (hitObject == wielder)
        {
            return;
        }
        if (hitObject.CompareTag("Enemy"))
        {
            Enemy enemyScript = hitObject.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.Die();
            }
        }
        else if (hitObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = hitObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Die();
            }
        }
    }
    void OnTriggerEnter2D(Collider2D hit)
    {
        if (isAttacking)
        {
            DealDamage(hit.gameObject);
        }
    }
    void OnCollisionEnter2D(Collision2D hit)
    {
        if (rb != null && rb.linearVelocity.magnitude > 2f)
        {
            Debug.Log("Collision");
            Debug.Log(hit.gameObject.name);
            DealDamage(hit.gameObject);
        }
    }
    void GunLocalTransform()
    {
        if(gameObject.CompareTag(null))
        {
            return;
        }
        if(gameObject.CompareTag("Pistol") && (transform.parent.name == "WeaponHolder"))
        {
            transform.localPosition = new Vector3(0f, 0.6f, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, 75f);
        }
    }
}