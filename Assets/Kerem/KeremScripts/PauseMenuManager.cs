using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager instance;
    public GameObject pauseMenuUI;
    public InputActionReference pauseActionRef;
    bool isPaused;
    private void OnEnable()
    {
        EnableInput();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        if (pauseActionRef != null && pauseActionRef.action != null)
            pauseActionRef.action.Disable();
            SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void EnableInput()
    {
        if (pauseActionRef != null && pauseActionRef.action != null)
        {
            pauseActionRef.action.Enable();
        }
    }
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        // CleanupDuplicateEventSystems();
    }
    void Update()
    {
        if (pauseActionRef.action.triggered)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        Cursor.lockState= CursorLockMode.Confined;
        Cursor.visible = false;
    }
    void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        Cursor.lockState= CursorLockMode.None;
        Cursor.visible = true;
    }
    public void QuitGame()
    {
        Application.Quit();
    }
//     void CleanupDuplicateEventSystems()
// {
//     UnityEngine.EventSystems.EventSystem[] eventSystems = FindObjectsByType<UnityEngine.EventSystems.EventSystem>();
    
//     if (eventSystems.Length > 1)
//     {
//         for (int i = 1; i < eventSystems.Length; i++)
//         {
//             Destroy(eventSystems[i].gameObject);
//         }
//     }
// }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    EnableInput();

        Time.timeScale = 1f;
        isPaused = false;

        if (pauseMenuUI == null)
        {
            GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.name == "PauseMenu" && obj.scene.isLoaded)
                {
                    pauseMenuUI = obj;
                    break;
                }
            }
        }

        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
            Debug.Log("[PauseMenuManager] UI Bağlandı: " + pauseMenuUI.name);
        }
        else
        {
            Debug.LogError("[PauseMenuManager] HATA:'PauseMenu' isimli obje bulunamadı.");
        }

        
}
}
