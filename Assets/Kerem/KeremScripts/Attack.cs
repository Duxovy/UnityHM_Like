using UnityEngine;
using UnityEngine.InputSystem;
public class Attack : MonoBehaviour
{
    public InputActionReference takeWeaponRef, attackRef;
    public LayerMask tookableLayer;
    public float tookingDistance;
    GameObject activeWeapon;
    void Update()
    {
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
        if(takeWeaponRef.action.triggered)
        {
            Collider2D[] tookableWeapons = Physics2D.OverlapCircleAll(transform.position, tookingDistance, tookableLayer);
            if(tookableWeapons.Length > 0 )
            {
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
            }
        }
    }
}