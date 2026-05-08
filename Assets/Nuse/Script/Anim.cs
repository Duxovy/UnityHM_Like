using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Animator_Script : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public Transform weaponholder;
    public InputActionReference attackref;
    public InputActionReference takeref;
    public Animation BatAnim;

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
        Melee script = weaponholder.GetComponentInChildren<Melee>();

        if (script !=null)
        {
            anim.SetBool("ispickup",true);
            if(attackref.action.WasPressedThisFrame())  
            anim.SetTrigger("Attack");
        }
        else
        {
            anim.SetBool("ispickup",false);
        }
       

        if (Input.GetMouseButtonDown(1))
        {
            anim.SetBool("ispickup",false);
        }

    }
    private void BatPivot()
    {
        
    }

}
