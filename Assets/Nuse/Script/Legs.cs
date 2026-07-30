using UnityEngine;
using UnityEngine.AI;

public class Legs : MonoBehaviour
{
    public Animator leganim;
    public Rigidbody2D rb;
    private float speed;

    private void Update() {
        Algı();
        
    }
    void Algı()
    {
        speed = rb.linearVelocity.magnitude;
        float currentspeed = rb.linearVelocity.magnitude;
        if(speed >= 0.1f)
        {
            leganim.SetBool("IsMove",true);
        }
        else
        {
            leganim.SetBool("IsMove",false);
        }
        leganim.SetFloat("speed",currentspeed);
    }
}
