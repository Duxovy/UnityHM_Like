using UnityEngine;
public class CrosshairController : MonoBehaviour
{
    Camera mainCamera;
    public float followSpeed = 25f;
    void Start()
    {
        mainCamera = Camera.main;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }
    void LateUpdate()
    {
        Vector2 mouseScreenPosition = Input.mousePosition;
        Vector3 targetPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);
        targetPosition.z = 0f;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed*Time.deltaTime);
    }
}