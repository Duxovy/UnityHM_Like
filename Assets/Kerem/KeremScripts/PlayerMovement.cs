using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [Header("References")]
    public InputActionReference moveRef;
    Rigidbody2D rb;
    Vector2 moveInput;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        moveInput = moveRef.action.ReadValue<Vector2>();
        CursorFollow();
    }
    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }
    void CursorFollow()
    {
        Vector2 mousePixelPos = Mouse.current.position.ReadValue();
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 pixelDifference = mousePixelPos - screenCenter;
        float cameraHeight = Camera.main.orthographicSize * 2f;
        float pixelToUnitRatio = cameraHeight / Screen.height;
        Vector2 worldOffset = pixelDifference * pixelToUnitRatio;
        transform.rotation = Quaternion.Euler(0, 0, (Mathf.Atan2(worldOffset.y, worldOffset.x) * Mathf.Rad2Deg) - 90f);
    }
}
