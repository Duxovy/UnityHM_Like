using UnityEngine;
using UnityEngine.InputSystem;

public class StealthLevellKeyScript : MonoBehaviour
{
    public GameObject player, key, door;
    public InputActionReference interactRef;
    float distanceToPlayer;
    Rigidbody2D doorRb;
    void Awake()
    {
        doorRb = door.GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if(interactRef.action.WasPressedThisFrame())
        {
            distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            if (distanceToPlayer <= 2f)
            {
                Destroy(gameObject);
                doorRb.constraints &= ~RigidbodyConstraints2D.FreezeRotation;
            }
        } 
    }
}
