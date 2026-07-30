using UnityEngine;
using UnityEngine.InputSystem;

public class CameraTargetController : MonoBehaviour
{
    public InputActionReference lookFurtherRef;
    public Transform player; 
    [Range(0.1f, 2f)] 
    public float normalInfluence; 
    [Range(0.1f, 2f)]
    public float aimInfluence;
    public float smoothSpeed;
    [Range(0.1f, 2f)]
    public float horizontalLimit;
    [Range(0.1f, 2f)]
    public float verticalLimit;
    float currentInfluence;
    Camera cam;
    float targetInluence;
    private void OnEnable()
    {
        if (lookFurtherRef != null && lookFurtherRef.action != null)
            lookFurtherRef.action.Enable();
    }

    private void OnDisable()
    {
        if (lookFurtherRef != null && lookFurtherRef.action != null)
            lookFurtherRef.action.Disable();
    }
    void Start()
    {
        currentInfluence = normalInfluence;
        cam = Camera.main;
    }
    void LateUpdate()
    {
        if (player == null || Camera.main == null)
        {
            return;
        }
        if(lookFurtherRef.action.ReadValue<float>() > 0.1f)
        {
            targetInluence = aimInfluence;
        }
        else
        {
            targetInluence = normalInfluence;
        }
        currentInfluence = Mathf.Lerp(currentInfluence, targetInluence, Time.deltaTime * smoothSpeed);

        Vector2 mousePixelPos = Mouse.current.position.ReadValue(); // Mouse un ekranin sol altindan itibaren kac pixel uzakta oldugunu buldum
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 pixelDifference = mousePixelPos - screenCenter; // Mouse un ekranın merkezinden kaç pixel uzakta oldugunu buldum
        float cameraHeight = Camera.main.orthographicSize * 2f; // orthographicSize ekranin ortasindan üstüne kadar olan uzunlugu verir(metre cinsinden)
        float pixelToUnitRatio = cameraHeight / Screen.height; // metre bölü pixel diyerek her pixel in  kac metre oldugunu buldum
        Vector2 worldOffset = pixelDifference * pixelToUnitRatio; // mouse un ekranin ortasindan kac metre uzakta oldugunu buldum

        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * cam.aspect;
        float maxX = horzExtent * horizontalLimit;
        float maxY = vertExtent * verticalLimit;
        float targetX = Mathf.Clamp(worldOffset.x * currentInfluence, -maxX, maxX);
        float targetY = Mathf.Clamp(worldOffset.y * currentInfluence, -maxY, maxY);
        Vector3 targetPos = new Vector3(player.position.x + targetX, player.position.y + targetY, player.position.z);
        transform.position = targetPos;
    }
}