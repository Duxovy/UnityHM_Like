using UnityEngine;

public class Firearm : MonoBehaviour
{
    void Update()
    {
        MousePos();

    }
    void MousePos()
    {
        Vector2 mousePixelPos = Mouse.current.position.ReadValue();
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 pixelDifference = mousePixelPos - screenCenter;
        float cameraHeight = Camera.main.orthographicSize * 2f;
        float pixelToUnitRatio = cameraHeight / Screen.height;
        Vector2 worldOffset = pixelDifference * pixelToUnitRatio;
    }
}