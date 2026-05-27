using UnityEngine;

public class DoorScript : MonoBehaviour
{
    [SerializeField] float rotationSpeed;
    [SerializeField] float edgeAngles;
    [SerializeField] float closingSpeed;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        float currentAngle = transform.localEulerAngles.z;
        Debug.Log(Mathf.Abs(rb.angularVelocity));
        if(currentAngle <= edgeAngles && currentAngle >= -edgeAngles && Mathf.Abs(rb.angularVelocity) <= closingSpeed)
        {
            rb.angularVelocity = 0f;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, 0), Time.deltaTime * rotationSpeed);
        }
    }
}
