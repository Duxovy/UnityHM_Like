using UnityEngine;
using UnityEngine.InputSystem;
public class Attack : MonoBehaviour
{
    public InputActionReference takeWeaponRef, attackRef;
    public LayerMask tookableLayer;
    public float tookingDistance;
    GameObject activeWeapon = null;
    void Update()
    {
        ThrowWeapon();
        TakeWeapon();
        MeleeAttack();
    }
    void MeleeAttack()
    {
        if(attackRef.action.triggered && activeWeapon != null)
        {
            Debug.Log("Attack");
            Melee meleeOnMyHand = activeWeapon.GetComponent<Melee>();
            if(meleeOnMyHand != null)
            {
                meleeOnMyHand.Attacking();
            }
        }
    }
    void TakeWeapon()
    {
        if (takeWeaponRef.action.triggered && activeWeapon == null)
        {
            Collider2D[] tookableWeapons = Physics2D.OverlapCircleAll(transform.position, tookingDistance, tookableLayer);
            if (tookableWeapons.Length > 0)
            {
                Debug.Log("Take Weapon");
                Collider2D nearestWeapon = null;
                float nearestDistance = tookingDistance + 1f;
                foreach (Collider2D weapon in tookableWeapons)
                {
                    float currentDistance = Vector2.Distance(transform.position, weapon.transform.position);
                    if(currentDistance < nearestDistance)
                    {
                        nearestDistance = currentDistance;
                        nearestWeapon = weapon;
                    }
                }
                activeWeapon = nearestWeapon.gameObject;
                activeWeapon.transform.SetParent(transform);
                activeWeapon.transform.localPosition = Vector3.zero;
                activeWeapon.transform.localRotation = Quaternion.identity;
                activeWeapon.layer = LayerMask.NameToLayer("melee");
                activeWeapon.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                activeWeapon.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                activeWeapon.GetComponent<Rigidbody2D>().angularVelocity = 0f;
            }
        }
    }
    void ThrowWeapon()
    {
        if(takeWeaponRef.action.triggered && activeWeapon != null)
        {
            Rigidbody2D rb = activeWeapon.GetComponent<Rigidbody2D>();
            activeWeapon.transform.SetParent(null);
            activeWeapon.layer = LayerMask.NameToLayer("tookableLayer");
            rb.bodyType = RigidbodyType2D.Dynamic;
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0f;
            Vector2 throwDirection = (mousePos - transform.position).normalized;
            float throwPower = 25f;
            rb.AddForce(throwDirection * throwPower, ForceMode2D.Impulse);
            rb.AddTorque(-30f);
            //if (activeWeapon != null)
            //{
            //    activeWeapon.GetComponent<Collider2D>().enabled = true;
            //}
            activeWeapon = null;
        }
    }
}