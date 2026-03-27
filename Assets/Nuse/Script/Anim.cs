using System;
using Unity.VisualScripting;
using UnityEngine;

public class Animator_Script : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;

    private float hareketkontrol = 0.1f;

    private void Awake() {
        rb = GetComponentInParent<Rigidbody2D>();
        anim= GetComponent<Animator>();
        anim.SetBool("isMove",false);
    }
    
    private void Update() {
        updateanim();
    }

    private void updateanim()
    {
        float anlıkhız = rb.linearVelocity.magnitude;
        if(anlıkhız> hareketkontrol)
        {
            anim.SetBool("isMove",true);
        }
        else
        {
            anim.SetBool("isMove",false);
        }
    }

}
