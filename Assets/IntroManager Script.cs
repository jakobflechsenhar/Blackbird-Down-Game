using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    [Header("Title Elements")]
    public GameObject titleCanvas;
    public TextMeshProUGUI titleText;
    public float shakeIntensity = 0.1f; // How much letters shake
    public float fadeOutDuration = 0.7f; // How long to fade
    
    [Header("Player")]
    public GameObject sr71;
    public MonoBehaviour playerMovementScript; // Drag your movement script here
    
    [Header("Timing")]
    public float introFlySpeed = 8f;
    public float titleHitDistance = 2f;
    public float controlDelay = 1f;
    public float cameraSlideTime = 1.5f; // How long camera takes to slide
    
    [Header("Gameplay Position")]
    public float gameplayStartX = -5f; // Where plane should be for gameplay
    
    [Header("Effects")]
    public GameObject letterBreakPrefab; // Optional particle effect
    public AudioSource engineSound;
    public AudioSource breakSound;
    
    private bool hasHitTitle = false;
    private bool introComplete = false;
    private Rigidbody2D planeRB;
    private float originalGravity;
    private Vector3 originalCameraPos;
    
    void Start()
    {
        StartIntroSequence();
    }
    
    void StartIntroSequence()
    {
        // Store original camera position
        originalCameraPos = Camera.main.transform.position;
        
        // Disable player control initially
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;
        
        // Position SR71 to the left of screen
        sr71.transform.position = new Vector3(-15, 0, 0);
        
        // Start the fly-in
        StartCoroutine(IntroFlyThrough());
    }
    
    IEnumerator IntroFlyThrough()
    {
        // Gradually increase engine sound
        if (engineSound != null)
        {
            engineSound.volume = 0.3f;
            engineSound.Play();
        }
        
        // Disable gravity during intro so plane doesn't fall
        planeRB = sr71.GetComponent<Rigidbody2D>();
        if (planeRB != null) 
        {
            originalGravity = planeRB.gravityScale;
            planeRB.gravityScale = 0;
            planeRB.linearVelocity = Vector2.zero;
        }
        
        // Fly the plane automatically
        while (!introComplete)
        {
            // Move SR71 right
            sr71.transform.Translate(Vector3.right * introFlySpeed * Time.deltaTime);
            
            // Check distance to title (when plane reaches center)
            if (!hasHitTitle && sr71.transform.position.x >= 0)
            {
                hasHitTitle = true;
                ExplodeTitle();
                introComplete = true; // Stop moving the plane
            }
            
            yield return null;
        }
        
        // Plane has stopped at center, now do camera transition
        StartCoroutine(TransitionToGameplay());
    }
    
    IEnumerator TransitionToGameplay()
    {
        // Wait a brief moment after impact
        yield return new WaitForSeconds(0.3f);
        
        // Store plane's current position (should be around x=0)
        Vector3 planeHitPosition = sr71.transform.position;
        
        // Calculate exactly how far camera needs to move
        // If plane is at x=0 and needs to appear at x=-5, camera moves right by 5
        float cameraMovementNeeded = planeHitPosition.x - gameplayStartX;
        
        // Slide camera to make plane appear at gameplay position
        float elapsed = 0;
        Vector3 startCameraPos = Camera.main.transform.position;
        Vector3 targetCameraPos = startCameraPos + new Vector3(cameraMovementNeeded, 0, 0);
        
        while (elapsed < cameraSlideTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / cameraSlideTime;
            
            // Use smooth curve for camera movement
            float smoothT = Mathf.SmoothStep(0, 1, t);
            
            // Move camera right (makes plane appear to move left in frame)
            Camera.main.transform.position = Vector3.Lerp(startCameraPos, targetCameraPos, smoothT);
            
            // Keep plane at same world position (stationary)
            sr71.transform.position = planeHitPosition;
            
            yield return null;
        }
        
        // Camera is now offset, plane appears at correct position
        // No need to reset anything - just continue with gameplay
        
        // Continue with cleanup
        StartCoroutine(CleanupIntro());
    }
    
    void ExplodeTitle()
    {
        if (breakSound != null)
            breakSound.Play();
        
        // Add camera shake when title breaks
        StartCoroutine(CameraShake(0.3f, 0.2f));
        
        // Simply shake and fade the entire title without breaking it apart
        StartCoroutine(ShakeAndFadeWholeTitle());
    }
    
    IEnumerator ShakeAndFadeWholeTitle()
    {
        // Store original position
        Vector3 originalPosition = titleText.transform.localPosition;
        Color originalColor = titleText.color;
        float elapsed = 0;
        
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / fadeOutDuration;
            
            // Shake effect (gets smaller as it fades)
            float currentShake = shakeIntensity * (1 - progress) * 1f; // Multiply by 10 for more visible shake
            float shakeX = Random.Range(-currentShake, currentShake);
            float shakeY = Random.Range(-currentShake, currentShake);
            titleText.transform.localPosition = originalPosition + new Vector3(shakeX, shakeY, 0);
            
            // Fade effect
            float alpha = Mathf.Lerp(1, 0, progress);
            titleText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            
            yield return null;
        }
        
        // Hide the text completely
        titleText.enabled = false;
    }
    
    IEnumerator CameraShake(float duration, float magnitude)
    {
        // Store the current camera position (which might be offset from original)
        Vector3 shakeBasePos = Camera.main.transform.position;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            Camera.main.transform.position = shakeBasePos + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Camera.main.transform.position = shakeBasePos;
    }
    
    IEnumerator CleanupIntro()
    {
        Debug.Log("Starting cleanup intro");
        
        // Enable player control
        yield return new WaitForSeconds(controlDelay);
        
        // Re-enable gravity AND controls at the same time
        if (planeRB != null)
        {
            planeRB.gravityScale = originalGravity;
            Debug.Log("Gravity re-enabled");
        }
        
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
            Debug.Log("Player control enabled");
        }
        else
        {
            Debug.LogError("Player movement script is null!");
        }
        
        // Increase engine volume to full
        if (engineSound != null)
        {
            float elapsed = 0;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                engineSound.volume = Mathf.Lerp(0.3f, 1f, elapsed);
                yield return null;
            }
        }
        
        // Destroy title canvas after a delay
        yield return new WaitForSeconds(2f);
        if (titleCanvas != null)
            Destroy(titleCanvas);
        
        // Start spawning enemies
        GameObject spawner = GameObject.Find("PlaneSpawner");
        if (spawner != null)
        {
            spawner.SetActive(true);
            Debug.Log("PlaneSpawner activated");
        }
        else
        {
            Debug.LogWarning("PlaneSpawner not found - make sure it exists in scene");
        }
        
        Debug.Log("Cleanup complete");
    }
}





/*
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    [Header("Title Elements")]
    public GameObject titleCanvas;
    public TextMeshProUGUI titleText;
    public float shakeIntensity = 0.5f; // How much letters shake
    public float fadeOutDuration = 1.5f; // How long to fade
    
    [Header("Player")]
    public GameObject sr71;
    public MonoBehaviour playerMovementScript; // Drag your movement script here
    
    [Header("Timing")]
    public float introFlySpeed = 8f;
    public float titleHitDistance = 2f;
    public float controlDelay = 1f;
    
    [Header("Effects")]
    public GameObject letterBreakPrefab; // Optional particle effect
    public AudioSource engineSound;
    public AudioSource breakSound;
    
    private bool hasHitTitle = false;
    private bool introComplete = false;
    private Rigidbody2D planeRB;
    private float originalGravity;
    
    void Start()
    {
        StartIntroSequence();
    }
    
    void StartIntroSequence()
    {
        // Disable player control initially
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;
        
        // Position SR71 to the left of screen
        sr71.transform.position = new Vector3(-15, 0, 0);
        
        // Start the fly-in
        StartCoroutine(IntroFlyThrough());
    }
    
    IEnumerator IntroFlyThrough()
    {
        // Gradually increase engine sound
        if (engineSound != null)
        {
            engineSound.volume = 0.3f;
            engineSound.Play();
        }
        
        // Disable gravity during intro so plane doesn't fall
        planeRB = sr71.GetComponent<Rigidbody2D>();
        if (planeRB != null) 
        {
            originalGravity = planeRB.gravityScale;
            planeRB.gravityScale = 0;
            planeRB.linearVelocity = Vector2.zero;
        }
        
        // Fly the plane automatically
        while (!introComplete)
        {
            // Move SR71 right
            sr71.transform.Translate(Vector3.right * introFlySpeed * Time.deltaTime);
            
            // Check distance to title (when plane reaches center)
            if (!hasHitTitle && sr71.transform.position.x >= 0)
            {
                hasHitTitle = true;
                ExplodeTitle();
            }
            
            // Enable controls after passing through
            if (sr71.transform.position.x >= 5)
            {
                introComplete = true;
            }
            
            yield return null;
        }
        
        // Don't re-enable gravity here - wait for cleanup
        // Fade out any remaining title elements
        StartCoroutine(CleanupIntro());
    }
    
    void ExplodeTitle()
    {
        if (breakSound != null)
            breakSound.Play();
        
        // Add camera shake when title breaks
        StartCoroutine(CameraShake(0.3f, 0.2f));
        
        // Simply shake and fade the entire title without breaking it apart
        StartCoroutine(ShakeAndFadeWholeTitle());
    }
    
    IEnumerator ShakeAndFadeWholeTitle()
    {
        // Store original position
        Vector3 originalPosition = titleText.transform.localPosition;
        Color originalColor = titleText.color;
        float elapsed = 0;
        
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / fadeOutDuration;
            
            // Shake effect (gets smaller as it fades)
            float currentShake = shakeIntensity * (1 - progress) * 0.8f; // Multiply by 10 for more visible shake
            float shakeX = Random.Range(-currentShake, currentShake);
            float shakeY = Random.Range(-currentShake, currentShake);
            titleText.transform.localPosition = originalPosition + new Vector3(shakeX, shakeY, 0);
            
            // Fade effect
            float alpha = Mathf.Lerp(1, 0, progress);
            titleText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            
            yield return null;
        }
        
        // Hide the text completely
        titleText.enabled = false;
    }
    
    IEnumerator CameraShake(float duration, float magnitude)
    {
        Vector3 originalPos = Camera.main.transform.position;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            Camera.main.transform.position = originalPos + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Camera.main.transform.position = originalPos;
    }
    
    IEnumerator CleanupIntro()
    {
        Debug.Log("Starting cleanup intro");
        
        // Enable player control
        yield return new WaitForSeconds(controlDelay);
        
        // Re-enable gravity AND controls at the same time
        if (planeRB != null)
        {
            planeRB.gravityScale = originalGravity;
            Debug.Log("Gravity re-enabled");
        }
        
        // Reset plane position to left side for normal gameplay
        sr71.transform.position = new Vector3(-5, 0, 0);
        
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
            Debug.Log("Player control enabled");
        }
        else
        {
            Debug.LogError("Player movement script is null!");
        }
        
        // Increase engine volume to full
        if (engineSound != null)
        {
            float elapsed = 0;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                engineSound.volume = Mathf.Lerp(0.3f, 1f, elapsed);
                yield return null;
            }
        }
        
        // Destroy title canvas after a delay
        yield return new WaitForSeconds(2f);
        if (titleCanvas != null)
            Destroy(titleCanvas);
        
        // Start spawning enemies
        GameObject spawner = GameObject.Find("PlaneSpawner");
        if (spawner != null)
        {
            spawner.SetActive(true);
            Debug.Log("PlaneSpawner activated");
        }
        else
        {
            Debug.LogWarning("PlaneSpawner not found - make sure it exists in scene");
        }
        
        Debug.Log("Cleanup complete");
    }
}

*/




/*

using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    [Header("Title Elements")]
    public GameObject titleCanvas;
    public TextMeshProUGUI titleText;
    public float titleBreakForce = 10f;
    
    [Header("Player")]
    public GameObject sr71;
    public MonoBehaviour playerMovementScript; // Drag your movement script here
    
    [Header("Timing")]
    public float introFlySpeed = 8f;
    public float titleHitDistance = 2f;
    public float controlDelay = 1f;
    
    [Header("Effects")]
    public GameObject letterBreakPrefab; // Optional particle effect
    public AudioSource engineSound;
    public AudioSource breakSound;
    
    private bool hasHitTitle = false;
    private bool introComplete = false;
    private Rigidbody2D planeRB;
    private float originalGravity;
    
    void Start()
    {
        StartIntroSequence();
    }
    
    void StartIntroSequence()
    {
        // Disable player control initially
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;
        
        // Position SR71 to the left of screen
        sr71.transform.position = new Vector3(-15, 0, 0);
        
        // Start the fly-in
        StartCoroutine(IntroFlyThrough());
    }
    
    IEnumerator IntroFlyThrough()
    {
        // Gradually increase engine sound
        if (engineSound != null)
        {
            engineSound.volume = 0.3f;
            engineSound.Play();
        }
        
        // Disable gravity during intro so plane doesn't fall
        planeRB = sr71.GetComponent<Rigidbody2D>();
        if (planeRB != null) 
        {
            originalGravity = planeRB.gravityScale;
            planeRB.gravityScale = 0;
            planeRB.linearVelocity = Vector2.zero;
        }
        
        // Fly the plane automatically
        while (!introComplete)
        {
            // Move SR71 right
            sr71.transform.Translate(Vector3.right * introFlySpeed * Time.deltaTime);
            
            // Check distance to title (when plane reaches center)
            if (!hasHitTitle && sr71.transform.position.x >= 0)
            {
                hasHitTitle = true;
                ExplodeTitle();
            }
            
            // Enable controls after passing through
            if (sr71.transform.position.x >= 5)
            {
                introComplete = true;
            }
            
            yield return null;
        }
        
        // Don't re-enable gravity here - wait for cleanup
        // Fade out any remaining title elements
        StartCoroutine(CleanupIntro());
    }
    
    void ExplodeTitle()
    {
        if (breakSound != null)
            breakSound.Play();
        
        // Add camera shake when title breaks
        StartCoroutine(CameraShake(0.3f, 0.2f));
        
        // Convert text to individual letter objects that can break apart
        StartCoroutine(BreakTitleAnimation());
    }
    
    IEnumerator BreakTitleAnimation()
    {
        string text = titleText.text;
        
        // Hide original text
        titleText.enabled = false;
        
        // Create individual letter objects
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ') continue; // Skip spaces
            
            // Create a new GameObject for each letter
            GameObject letterObj = new GameObject("Letter_" + text[i]);
            letterObj.transform.SetParent(titleCanvas.transform);
            
            // Add TextMeshPro component
            TextMeshProUGUI letterText = letterObj.AddComponent<TextMeshProUGUI>();
            letterText.text = text[i].ToString();
            letterText.font = titleText.font;
            letterText.fontSize = titleText.fontSize;
            letterText.color = titleText.color;
            letterText.alignment = TextAlignmentOptions.Center;
            
            // Position the letter
            float spacing = 1.5f; // Adjust based on your title size
            float totalWidth = text.Length * spacing;
            float xPos = -totalWidth/2 + (i * spacing);
            letterObj.transform.localPosition = new Vector3(xPos, 0, 0);
            
            // Add 2D physics for breaking effect
            Rigidbody2D rb = letterObj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0; // No gravity for letters
            

            Vector2 explosionForce = new Vector2(
                0,  // No horizontal movement
                Random.Range(1f, 1.5f)  // Only upward
            ) * titleBreakForce;
            rb.AddForce(explosionForce, ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-0.2f, 0.2f), ForceMode2D.Impulse);

            
            // Fade out over time
            StartCoroutine(FadeAndDestroy(letterObj, 2f));
        }
        
        yield return null;
    }
    
    IEnumerator FadeAndDestroy(GameObject obj, float duration)
    {
        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        Color startColor = text.color;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, elapsed / duration);
            text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }
        
        Destroy(obj);
    }
    
    IEnumerator CameraShake(float duration, float magnitude)
    {
        Vector3 originalPos = Camera.main.transform.position;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            Camera.main.transform.position = originalPos + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Camera.main.transform.position = originalPos;
    }
    
    IEnumerator CleanupIntro()
    {
        Debug.Log("Starting cleanup intro");
        
        // Enable player control
        yield return new WaitForSeconds(controlDelay);
        
        // Re-enable gravity AND controls at the same time
        if (planeRB != null)
        {
            planeRB.gravityScale = originalGravity;
            Debug.Log("Gravity re-enabled");
        }
        
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
            Debug.Log("Player control enabled");
        }
        else
        {
            Debug.LogError("Player movement script is null!");
        }
        
        // Increase engine volume to full
        if (engineSound != null)
        {
            float elapsed = 0;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                engineSound.volume = Mathf.Lerp(0.3f, 1f, elapsed);
                yield return null;
            }
        }
        
        // Destroy title canvas after a delay
        yield return new WaitForSeconds(2f);
        if (titleCanvas != null)
            Destroy(titleCanvas);
        
        // Start spawning enemies
        GameObject spawner = GameObject.Find("PlaneSpawner");
        if (spawner != null)
        {
            spawner.SetActive(true);
            Debug.Log("PlaneSpawner activated");
        }
        else
        {
            Debug.LogWarning("PlaneSpawner not found - make sure it exists in scene");
        }
        
        Debug.Log("Cleanup complete");
    }
}

*/







/*
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    [Header("Title Elements")]
    public GameObject titleCanvas;
    public TextMeshProUGUI titleText;
    public float titleBreakForce = 10f;
    
    [Header("Player")]
    public GameObject sr71;
    public MonoBehaviour playerMovementScript; // Drag your movement script here
    
    [Header("Timing")]
    public float introFlySpeed = 8f;
    public float titleHitDistance = 2f;
    public float controlDelay = 1f;
    
    [Header("Effects")]
    public GameObject letterBreakPrefab; // Optional particle effect
    public AudioSource engineSound;
    public AudioSource breakSound;
    
    private bool hasHitTitle = false;
    private bool introComplete = false;
    
    void Start()
    {
        StartIntroSequence();
    }
    
    void StartIntroSequence()
    {
        // Disable player control initially
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;
        
        // Position SR71 to the left of screen
        sr71.transform.position = new Vector3(-15, 0, 0);
        
        // Start the fly-in
        StartCoroutine(IntroFlyThrough());
    }
    
    IEnumerator IntroFlyThrough()
    {
        // Gradually increase engine sound
        if (engineSound != null)
        {
            engineSound.volume = 0.3f;
            engineSound.Play();
        }
        
        // Disable gravity during intro so plane doesn't fall
        Rigidbody2D rb = sr71.GetComponent<Rigidbody2D>();
        float originalGravity = 1f;
        if (rb != null) 
        {
            originalGravity = rb.gravityScale;
            rb.gravityScale = 0;
        }
        
        // Fly the plane automatically
        while (!introComplete)
        {
            // Move SR71 right
            sr71.transform.Translate(Vector3.right * introFlySpeed * Time.deltaTime);
            
            // Check distance to title
            if (!hasHitTitle && sr71.transform.position.x >= -titleHitDistance)
            {
                hasHitTitle = true;
                ExplodeTitle();
            }
            
            // Enable controls after passing through
            if (sr71.transform.position.x >= titleHitDistance)
            {
                introComplete = true;
            }
            
            yield return null;
        }
        
        // Re-enable gravity when intro ends
        if (rb != null) 
            rb.gravityScale = originalGravity;
        
        // Fade out any remaining title elements
        StartCoroutine(CleanupIntro());
    }
    
    void ExplodeTitle()
    {
        if (breakSound != null)
            breakSound.Play();
        
        // Add camera shake when title breaks
        StartCoroutine(CameraShake(0.3f, 0.2f));
        
        // Convert text to individual letter objects that can break apart
        StartCoroutine(BreakTitleAnimation());
    }
    
    IEnumerator BreakTitleAnimation()
    {
        string text = titleText.text;
        
        // Hide original text
        titleText.enabled = false;
        
        // Create individual letter objects
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ') continue; // Skip spaces
            
            // Create a new GameObject for each letter
            GameObject letterObj = new GameObject("Letter_" + text[i]);
            letterObj.transform.SetParent(titleCanvas.transform);
            
            // Add TextMeshPro component
            TextMeshProUGUI letterText = letterObj.AddComponent<TextMeshProUGUI>();
            letterText.text = text[i].ToString();
            letterText.font = titleText.font;
            letterText.fontSize = titleText.fontSize;
            letterText.color = titleText.color;
            letterText.alignment = TextAlignmentOptions.Center;
            
            // Position the letter
            float spacing = 1.5f; // Adjust based on your title size
            float totalWidth = text.Length * spacing;
            float xPos = -totalWidth/2 + (i * spacing);
            letterObj.transform.localPosition = new Vector3(xPos, 0, 0);
            
            // Add physics for breaking effect
            Rigidbody rb = letterObj.AddComponent<Rigidbody>();
            rb.useGravity = false; // We're in 2D-ish space
            
            // Add explosion force
            Vector3 explosionForce = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(0.5f, 1.5f),
                Random.Range(-0.5f, 0.5f)
            ) * titleBreakForce;
            
            rb.AddForce(explosionForce, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
            
            // Fade out over time
            StartCoroutine(FadeAndDestroy(letterObj, 2f));
        }
        
        yield return null;
    }
    
    IEnumerator FadeAndDestroy(GameObject obj, float duration)
    {
        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        Color startColor = text.color;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, elapsed / duration);
            text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }
        
        Destroy(obj);
    }
    
    IEnumerator CameraShake(float duration, float magnitude)
    {
        Vector3 originalPos = Camera.main.transform.position;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            Camera.main.transform.position = originalPos + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Camera.main.transform.position = originalPos;
    }
    
    IEnumerator CleanupIntro()
    {
        // Enable player control
        yield return new WaitForSeconds(controlDelay);
        
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;
        
        // Increase engine volume to full
        if (engineSound != null)
        {
            float elapsed = 0;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                engineSound.volume = Mathf.Lerp(0.3f, 1f, elapsed);
                yield return null;
            }
        }
        
        // Destroy title canvas after a delay
        yield return new WaitForSeconds(2f);
        Destroy(titleCanvas);
        
        // Start spawning enemies
        GameObject spawner = GameObject.Find("PlaneSpawner");
        if (spawner != null)
            spawner.SetActive(true);
    }
}
*/


/*

using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    [Header("Title Elements")]
    public GameObject titleCanvas;
    public TextMeshProUGUI titleText;
    public float titleBreakForce = 10f;
    
    [Header("Player")]
    public GameObject sr71;
    public MonoBehaviour playerMovementScript; // Drag your movement script here
    
    [Header("Timing")]
    public float introFlySpeed = 8f;
    public float titleHitDistance = 2f;
    public float controlDelay = 1f;
    
    [Header("Effects")]
    public GameObject letterBreakPrefab; // Optional particle effect
    public AudioSource engineSound;
    public AudioSource breakSound;
    
    private bool hasHitTitle = false;
    private bool introComplete = false;
    
    void Start()
    {
        StartIntroSequence();
    }
    
    void StartIntroSequence()
    {
        // Disable player control initially
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;
        
        // Position SR71 to the left of screen
        sr71.transform.position = new Vector3(-15, 0, 0);
        
        // Start the fly-in
        StartCoroutine(IntroFlyThrough());
    }
    
    IEnumerator IntroFlyThrough()
    {
        // Gradually increase engine sound
        if (engineSound != null)
        {
            engineSound.volume = 0.3f;
            engineSound.Play();
        }
        
        // Fly the plane automatically
        while (!introComplete)
        {
            // Move SR71 right
            sr71.transform.Translate(Vector3.right * introFlySpeed * Time.deltaTime);
            
            // Check distance to title
            if (!hasHitTitle && sr71.transform.position.x >= -titleHitDistance)
            {
                hasHitTitle = true;
                ExplodeTitle();
            }
            
            // Enable controls after passing through
            if (sr71.transform.position.x >= titleHitDistance)
            {
                introComplete = true;
            }
            
            yield return null;
        }
        
        // Fade out any remaining title elements
        StartCoroutine(CleanupIntro());
    }
    
    void ExplodeTitle()
    {
        if (breakSound != null)
            breakSound.Play();
        
        // Add camera shake when title breaks
        StartCoroutine(CameraShake(0.3f, 0.2f));
        
        // Convert text to individual letter objects that can break apart
        StartCoroutine(BreakTitleAnimation());
    }
    
    IEnumerator BreakTitleAnimation()
    {
        string text = titleText.text;
        
        // Hide original text
        titleText.enabled = false;
        
        // Create individual letter objects
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ') continue; // Skip spaces
            
            // Create a new GameObject for each letter
            GameObject letterObj = new GameObject("Letter_" + text[i]);
            letterObj.transform.SetParent(titleCanvas.transform);
            
            // Add TextMeshPro component
            TextMeshProUGUI letterText = letterObj.AddComponent<TextMeshProUGUI>();
            letterText.text = text[i].ToString();
            letterText.font = titleText.font;
            letterText.fontSize = titleText.fontSize;
            letterText.color = titleText.color;
            letterText.alignment = TextAlignmentOptions.Center;
            
            // Position the letter
            float spacing = 1.5f; // Adjust based on your title size
            float totalWidth = text.Length * spacing;
            float xPos = -totalWidth/2 + (i * spacing);
            letterObj.transform.localPosition = new Vector3(xPos, 0, 0);
            
            // Add physics for breaking effect
            Rigidbody rb = letterObj.AddComponent<Rigidbody>();
            rb.useGravity = false; // We're in 2D-ish space
            
            // Add explosion force
            Vector3 explosionForce = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(0.5f, 1.5f),
                Random.Range(-0.5f, 0.5f)
            ) * titleBreakForce;
            
            rb.AddForce(explosionForce, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
            
            // Fade out over time
            StartCoroutine(FadeAndDestroy(letterObj, 2f));
        }
        
        yield return null;
    }
    
    IEnumerator FadeAndDestroy(GameObject obj, float duration)
    {
        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        Color startColor = text.color;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, elapsed / duration);
            text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }
        
        Destroy(obj);
    }
    
    IEnumerator CameraShake(float duration, float magnitude)
    {
        Vector3 originalPos = Camera.main.transform.position;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            Camera.main.transform.position = originalPos + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Camera.main.transform.position = originalPos;
    }
    
    IEnumerator CleanupIntro()
    {
        // Enable player control
        yield return new WaitForSeconds(controlDelay);
        
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;
        
        // Increase engine volume to full
        if (engineSound != null)
        {
            float elapsed = 0;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                engineSound.volume = Mathf.Lerp(0.3f, 1f, elapsed);
                yield return null;
            }
        }
        
        // Destroy title canvas after a delay
        yield return new WaitForSeconds(2f);
        Destroy(titleCanvas);
        
        // Start spawning enemies
        GameObject spawner = GameObject.Find("PlaneSpawner");
        if (spawner != null)
            spawner.SetActive(true);
    }
}

*/



/*

using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    [Header("Title Elements")]
    public GameObject titleCanvas;
    public TextMeshProUGUI titleText;
    public float titleBreakForce = 10f;

    [Header("Player")]
    public GameObject sr71;
    public MonoBehaviour playerMovementScript; // Drag your movement script here

    [Header("Timing")]
    public float introFlySpeed = 8f;
    public float titleHitDistance = 2f;
    public float controlDelay = 1f;

    [Header("Effects")]
    public GameObject letterBreakPrefab; // Optional particle effect
    public AudioSource engineSound;
    public AudioSource breakSound;

    private bool hasHitTitle = false;
    private bool introComplete = false;

    void Start()
    {
        StartIntroSequence();
    }

    void StartIntroSequence()
    {
        // Disable player control initially
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        // Position SR71 to the left of screen
        sr71.transform.position = new Vector3(-15, 0, 0);

        // Start the fly-in
        StartCoroutine(IntroFlyThrough());
    }

    IEnumerator IntroFlyThrough()
    {
        // Gradually increase engine sound
        if (engineSound != null)
        {
            engineSound.volume = 0.3f;
            engineSound.Play();
        }

        // Fly the plane automatically
        while (!introComplete)
        {
            // Move SR71 right
            sr71.transform.Translate(Vector3.right * introFlySpeed * Time.deltaTime);

            // Check distance to title
            if (!hasHitTitle && sr71.transform.position.x >= -titleHitDistance)
            {
                hasHitTitle = true;
                ExplodeTitle();
            }

            // Enable controls after passing through
            if (sr71.transform.position.x >= titleHitDistance)
            {
                introComplete = true;
            }

            yield return null;
        }

        // Fade out any remaining title elements
        StartCoroutine(CleanupIntro());
    }

    void ExplodeTitle()
    {
        if (breakSound != null)
            breakSound.Play();

        // Convert text to individual letter objects that can break apart
        StartCoroutine(BreakTitleAnimation());
    }

    IEnumerator BreakTitleAnimation()
    {
        string text = titleText.text;

        // Hide original text
        titleText.enabled = false;

        // Create individual letter objects
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ') continue; // Skip spaces

            // Create a new GameObject for each letter
            GameObject letterObj = new GameObject("Letter_" + text[i]);
            letterObj.transform.SetParent(titleCanvas.transform);

            // Add TextMeshPro component
            TextMeshProUGUI letterText = letterObj.AddComponent<TextMeshProUGUI>();
            letterText.text = text[i].ToString();
            letterText.font = titleText.font;
            letterText.fontSize = titleText.fontSize;
            letterText.color = titleText.color;
            letterText.alignment = TextAlignmentOptions.Center;

            // Position the letter
            float spacing = 1.5f; // Adjust based on your title size
            float totalWidth = text.Length * spacing;
            float xPos = -totalWidth / 2 + (i * spacing);
            letterObj.transform.localPosition = new Vector3(xPos, 0, 0);

            // Add physics for breaking effect
            Rigidbody rb = letterObj.AddComponent<Rigidbody>();
            rb.useGravity = false; // We're in 2D-ish space

            // Add explosion force
            Vector3 explosionForce = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(0.5f, 1.5f),
                Random.Range(-0.5f, 0.5f)
            ) * titleBreakForce;

            rb.AddForce(explosionForce, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);

            // Fade out over time
            StartCoroutine(FadeAndDestroy(letterObj, 2f));
        }

        yield return null;
    }

    IEnumerator FadeAndDestroy(GameObject obj, float duration)
    {
        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        Color startColor = text.color;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, elapsed / duration);
            text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        Destroy(obj);
    }

    IEnumerator CleanupIntro()
    {
        // Enable player control
        yield return new WaitForSeconds(controlDelay);

        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        // Increase engine volume to full
        if (engineSound != null)
        {
            float elapsed = 0;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                engineSound.volume = Mathf.Lerp(0.3f, 1f, elapsed);
                yield return null;
            }
        }

        // Destroy title canvas after a delay
        yield return new WaitForSeconds(2f);
        Destroy(titleCanvas);

        // Start spawning enemies
        GameObject spawner = GameObject.Find("PlaneSpawner");
        if (spawner != null)
            spawner.SetActive(true);
    }
}

*/