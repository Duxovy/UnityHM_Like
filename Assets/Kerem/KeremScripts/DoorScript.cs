using UnityEngine;

public class DoorScript : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 10f;
    [SerializeField] float edgeAngles = 10f;
    [SerializeField] float closingSpeed = 10f;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        float currentAngle = transform.localEulerAngles.z;
        if(currentAngle < edgeAngles && currentAngle > -edgeAngles && Mathf.Abs(rb.angularVelocity) < closingSpeed)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, Time.deltaTime * rotationSpeed);
        }
    }
}
