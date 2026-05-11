using UnityEngine;

public class enemylegs : MonoBehaviour
{
    private Animator anim;
    private Vector3 lastposition;
    float speed;
    private void Awake() {
        anim = GetComponent<Animator>();
    }
    void Start()
    {
        lastposition = transform.position;
    }
    void Update()
    {
        Algı();
    }
    void Algı()
    {
        float mesafe = Vector3.Distance(lastposition,transform.position);
        speed = mesafe / Time.deltaTime;
        lastposition = transform.position;

        if(speed >= 0.1f)
        {
            anim.SetBool("IsMove",true);
        }
        else
        {
            anim.SetBool("IsMove",false);
        }
    }
}
