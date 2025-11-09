

/*
Debug 1
*/


using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public float gameOverDelay = 1.5f; // Add this to Inspector
    
    private bool isGameOver = false;
    
    public static GameManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        Time.timeScale = 1f;
    }
    
    public void GameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        StartCoroutine(ShowGameOverAfterDelay());
    }
    
    IEnumerator ShowGameOverAfterDelay()
    {
        // Wait for explosion to be visible
        yield return new WaitForSeconds(gameOverDelay);
        
        // Debug camera state BEFORE reset
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            Debug.Log($"Camera position BEFORE reset: {mainCamera.transform.position}");
            Debug.Log($"Camera rotation: {mainCamera.transform.rotation.eulerAngles}");
            
            // Reset camera to original center position
            mainCamera.transform.position = new Vector3(0, 0, -10);
            Debug.Log($"Camera position AFTER reset: {mainCamera.transform.position}");
        }
        
        // Check canvas settings
        if (gameOverPanel != null)
        {
            Canvas canvas = gameOverPanel.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"Canvas Render Mode: {canvas.renderMode}");
                Debug.Log($"Canvas World Camera: {canvas.worldCamera}");
                Debug.Log($"Canvas enabled: {canvas.enabled}");
                
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null)
                {
                    Debug.LogError("Canvas is set to Screen Space - Camera but no camera is assigned!");
                    canvas.worldCamera = mainCamera;
                    Debug.Log("Assigned Main Camera to Canvas");
                }
            }
            else
            {
                Debug.LogError("No Canvas component found in GameOverPanel parents!");
            }
        }
        
        // Now freeze and show UI
        Time.timeScale = 0f;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("Game Over Panel activated - should be visible now");
            Debug.Log($"Panel active state: {gameOverPanel.activeSelf}");
            Debug.Log($"Panel position: {gameOverPanel.transform.position}");
        }
        else
        {
            Debug.LogError("GameOverPanel is not assigned in GameManager!");
        }
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Time.timeScale = 1f;
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}











/* Debug 1

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public float gameOverDelay = 1.5f; // Add this to Inspector
    
    private bool isGameOver = false;
    
    public static GameManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        Time.timeScale = 1f;
    }
    
    public void GameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        StartCoroutine(ShowGameOverAfterDelay());
    }
    
    IEnumerator ShowGameOverAfterDelay()
    {
        // Wait for explosion to be visible
        yield return new WaitForSeconds(gameOverDelay);
        
        // IMPORTANT: Reset camera to center for UI visibility
        // The intro moved the camera, so we need to reset it
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            // Reset camera to original center position
            mainCamera.transform.position = new Vector3(0, 0, -10);
            Debug.Log($"Camera reset to center. Was at: {mainCamera.transform.position}");
        }
        
        // Now freeze and show UI
        Time.timeScale = 0f;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("Game Over Panel activated - should be visible now");
        }
        else
        {
            Debug.LogError("GameOverPanel is not assigned in GameManager!");
        }
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Time.timeScale = 1f;
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
*/





/*.  ORIGINAL

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public float gameOverDelay = 1.5f; // Add this to Inspector
    
    private bool isGameOver = false;
    
    public static GameManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        Time.timeScale = 1f;
    }
    
    public void GameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        StartCoroutine(ShowGameOverAfterDelay());
    }
    
    IEnumerator ShowGameOverAfterDelay()
    {
        // Wait for explosion to be visible
        yield return new WaitForSeconds(gameOverDelay);
        
        // Now freeze and show UI
        Time.timeScale = 0f;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("GameOverPanel is not assigned in GameManager!");
        }
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Time.timeScale = 1f;
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

*/






/*
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel; // The game over UI panel

    private bool isGameOver = false;

    // Singleton instance
    public static GameManager Instance { get; private set; }

    void Awake()
    {
        // Set up singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Make sure game over panel is hidden at start
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Ensure time is running
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (isGameOver) return; // Prevent multiple calls

        isGameOver = true;

        // Stop time (freezes all physics and animations)
        Time.timeScale = 0f;

        // Show game over UI
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER!");
    }

    public void RestartGame()
    {
        // Reset time scale
        Time.timeScale = 1f;

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        // Reset time scale before quitting
        Time.timeScale = 1f;

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

*/