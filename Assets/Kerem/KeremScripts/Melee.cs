using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class Melee : MonoBehaviour
{
    public InputActionReference attackRef;
    public float rightAngle, leftAngle, attackTime;
    bool attackingRight, isAttacking;
    Collider2D weaponCollider;
    void Awake()
    {
        weaponCollider = GetComponent<Collider2D>();   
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
    void OnTriggerEnter2D(Collider2D hit)
    {
        if(hit.CompareTag("Enemy"))
        {
            Debug.Log("Hit");
        }
    }
}
