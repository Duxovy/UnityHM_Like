using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class StoryManager : MonoBehaviour
{
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            if(currentSceneIndex == 19)
            {
                SceneManager.LoadScene(0);
            }
            else
            {
                SceneManager.LoadScene(currentSceneIndex + 1);
            }
        }
    }
}
