using UnityEngine;
using UnityEngine.InputSystem;
public class Attack : MonoBehaviour
{
    public InputActionReference takeWeaponRef, attackRef;
    public LayerMask tookableLayer;
    public float tookingDistance;
    [SerializeField] float throwingTorque, throwPower;
    public GameObject activeWeapon;
    SpriteRenderer[] spriteRenderers;
    void OnEnable()
    {
        if (takeWeaponRef != null && takeWeaponRef.action != null)
        {
            takeWeaponRef.action.Enable();
        }


        if (attackRef != null && attackRef.action != null)
        {
            attackRef.action.Enable();
        }

    }

    void OnDisable()
    {
        if (takeWeaponRef != null && takeWeaponRef.action != null)
        {
            takeWeaponRef.action.Disable();
        }
        if (attackRef != null && attackRef.action != null)
        {
            attackRef.action.Disable();
        }
    }
    void Update()
    {
        MousePos();
        if (takeWeaponRef.action.triggered)
        {
            if (activeWeapon != null)
            {
                ThrowWeapon();
            }
            else
            {
                TakeWeapon();
            }
        }
        if (attackRef.action.triggered && activeWeapon != null)
        {
            WeaponItem currentWeapon = activeWeapon.GetComponent<WeaponItem>();
            if(currentWeapon.type == WeaponType.Melee)
            {
                MeleeAttack();
            }
            else if (currentWeapon.type == WeaponType.Firearm)
            {
                ShootFirearm();
            }
        }
    }
    void MeleeAttack()
    {
        Melee meleeOnMyHand = activeWeapon.GetComponent<Melee>();
        if (meleeOnMyHand != null)
        {
            meleeOnMyHand.Attacking();
        }
    }
    void ShootFirearm()
    {
        Debug.Log("Shoot");
        Firearm firearmScript = activeWeapon.GetComponent<Firearm>();
        if (firearmScript != null)
        {
            firearmScript.Shoot();
        }
    }
    void TakeWeapon()
    {
        
        if (takeWeaponRef.action.triggered && activeWeapon == null)
        {
            Collider2D[] tookableWeapons = Physics2D.OverlapCircleAll(transform.position, tookingDistance, tookableLayer);
            if (tookableWeapons.Length > 0)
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
                Melee meleeScript = activeWeapon.GetComponent<Melee>();
                if (meleeScript != null)
                {
                    meleeScript.ResetWeaponState();
                }
                else
                {
                    activeWeapon.transform.localRotation = Quaternion.identity; 
                }
                activeWeapon.transform.localRotation = Quaternion.identity;
                activeWeapon.layer = LayerMask.NameToLayer("melee");
                activeWeapon.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                activeWeapon.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                activeWeapon.GetComponent<Rigidbody2D>().angularVelocity = 0f;
            }
        }
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.enabled = false;
        }
    }
    void ThrowWeapon()
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.enabled = true;
        }
        if(takeWeaponRef.action.triggered && activeWeapon != null)
        {
            Rigidbody2D rb = activeWeapon.GetComponent<Rigidbody2D>();
            activeWeapon.transform.SetParent(null);
            activeWeapon.layer = LayerMask.NameToLayer("tookableLayer");
            rb.bodyType = RigidbodyType2D.Dynamic;
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0f;
            Vector2 throwDirection = (mousePos - transform.position).normalized;
            rb.AddForce(throwDirection * throwPower, ForceMode2D.Impulse);
            rb.AddTorque(throwingTorque);
            Melee meleeScript = activeWeapon.GetComponent<Melee>();
            if (meleeScript != null)
            {
                meleeScript.OnThrown();
            }
            else 
            {
                activeWeapon.GetComponent<Collider2D>().enabled = true;
            }
            activeWeapon = null;
        }
    }
    void MousePos()
    {
        Vector2 mousePixelPos = Mouse.current.position.ReadValue();
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 pixelDifference = mousePixelPos - screenCenter;
        float cameraHeight = Camera.main.orthographicSize * 2f;
        float pixelToUnitRatio = cameraHeight / Screen.height;
        Vector2 worldOffset = pixelDifference * pixelToUnitRatio;
    }

}