using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Animator_Script : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public Firearm firearm;

    public Transform weaponholder;
    public InputActionReference attackref;
    public InputActionReference takeref;

    private float border = 0.1f;

    private void Awake() {
        rb = GetComponentInParent<Rigidbody2D>();
        anim= GetComponent<Animator>();
        anim.SetBool("isMove",false);
        anim.SetBool("ispickup",false);
    }
    
    private void Update() {
        updateanim();
        CheckandAnim();
    }

    private void updateanim()
    {
        float currentspeed = rb.linearVelocity.magnitude;
        if(currentspeed> border)
        {
            anim.SetBool("isMove",true);
        }
        else
        {
            anim.SetBool("isMove",false);
        }
    }

    private void CheckandAnim()

    {
        WeaponItem currentweapon = weaponholder.GetComponentInChildren<WeaponItem>();

        if (currentweapon !=null)
        {
            if(currentweapon.type == WeaponType.Melee){
               anim.SetBool("ispickup",true);
               if(attackref.action.WasPressedThisFrame())  
                anim.SetTrigger("Attack");
            }
            
            else if (currentweapon.type == WeaponType.Firearm)
            {
                anim.SetBool("pickgun",true);

                Firearm currentFirearm = currentweapon.GetComponent<Firearm>();

                if (currentFirearm != null)
            {
                int bulletcount = currentFirearm.pistolMag; 

                if (bulletcount >= 1)
                {
                    if (attackref.action.WasPressedThisFrame())
                    {
                        anim.SetTrigger("Attack");
                    }
                }
                else 
                {
                    if (attackref.action.WasPressedThisFrame())
                    {
                        Debug.Log("No bullets!");
                    }
                }
            }
            }
        }
        else
        {
            anim.SetBool("ispickup",false);
            anim.SetBool("pickgun",false);
        }
       

        if (Input.GetMouseButtonDown(1))
        {
            anim.SetBool("ispickup",false);
            anim.SetBool("pickgun",false);
        }

    }
    

}
