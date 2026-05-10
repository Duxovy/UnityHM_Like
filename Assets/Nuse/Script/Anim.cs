using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Animator_Script : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    private int maxfirecount = 6;
    private int currentfirecount=0;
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
                if(currentfirecount <= maxfirecount){
                if(attackref.action.WasPressedThisFrame()) {
                anim.SetTrigger("Attack");
                currentfirecount++;
                }
                else Debug.Log("No bullets!");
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
