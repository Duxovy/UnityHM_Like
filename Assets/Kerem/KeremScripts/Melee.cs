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
    void Awake()
    {
        weaponCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>(); 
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
        float starAngle = attackingRight ? leftAngle : rightAngle;
        float endAngle = attackingRight ? rightAngle : leftAngle;
        float timer = 0f;
        while(timer < attackTime)
        {
            timer += Time.deltaTime;
            float ratio = timer / attackTime;
            float currentAngle = Mathf.LerpAngle(starAngle, endAngle, ratio);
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
        }
    }
    public void OnThrown()
    {
        StopAllCoroutines();
        isAttacking = false;
        
        if (weaponCollider != null) 
        {
            weaponCollider.enabled = true;
        }
    }

    void OnTriggerEnter2D(Collider2D hit)
    {
        if(hit.CompareTag("Enemy"))
        {
            if (isAttacking || (rb != null && rb.linearVelocity.magnitude > 2f))
            {
                Debug.Log("Hit - Düşmana hasar verildi!");
            }
        }
    }
}
