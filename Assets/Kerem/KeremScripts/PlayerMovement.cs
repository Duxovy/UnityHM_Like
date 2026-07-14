using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] GameObject circle;
    [Header("References")]
    public InputActionReference moveRef, crouchRef;
    Rigidbody2D rb;
    Vector2 moveInput;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void OnEnable()
    {
        if (moveRef != null && moveRef.action != null) moveRef.action.Enable();
        if (crouchRef != null && crouchRef.action != null) crouchRef.action.Enable();
    }

    void OnDisable()
    {
        if (moveRef != null && moveRef.action != null) moveRef.action.Disable();
        if (crouchRef != null && crouchRef.action != null) crouchRef.action.Disable();
    }
    void Update()
    {
        if(Time.timeScale == 0f)
        {
            return;
        }
        moveInput = moveRef.action.ReadValue<Vector2>();
        CursorFollow();
        Crouching();
    }
    void FixedUpdate()
    {
        if(!circle.activeSelf)
        {
            rb.linearVelocity = moveInput * moveSpeed / 2f;
        }
        else
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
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
    void Crouching()
    {
        if(crouchRef.action.WasPressedThisFrame())
        {
            circle.SetActive(!circle.activeSelf);
        }
    }
}