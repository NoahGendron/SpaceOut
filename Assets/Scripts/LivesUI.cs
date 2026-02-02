using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LivesUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("TextMeshPro component used to display the current lives.")]
    public TMP_Text livesText;

    [Tooltip("Optional: heart icons to visually represent lives.")]
    public Image[] lifeIcons;

    [Tooltip("Color for hearts that represent remaining lives.")]
    public Color fullColor = Color.white;

    [Tooltip("Color for hearts representing lost lives.")]
    public Color emptyColor = new Color(1f, 1f, 1f, 0.2f);

    private RunManager runManager;
    private bool subscribed = false;

    private void Start()
    {
        // Try to get the RunManager reference once the scene has started
        runManager = RunManager.Instance;
        if (runManager == null)
        {
            // Fallback: try to find it in the scene
            runManager = FindObjectOfType<RunManager>();
        }

        if (runManager != null)
        {
            runManager.OnLivesChanged += HandleLivesChanged;
            subscribed = true;

            // Initialize immediately
            HandleLivesChanged(runManager.CurrentLives, runManager.MaxLives);
        }
        else
        {
            Debug.LogWarning("LivesUI: No RunManager found in scene.");
        }
    }

    private void OnDestroy()
    {
        if (subscribed && runManager != null)
        {
            runManager.OnLivesChanged -= HandleLivesChanged;
        }
    }

    private void HandleLivesChanged(int current, int max)
    {
        // Update TMP text
        if (livesText != null)
        {
            livesText.text = $"{current} / {max}";
            // Or: livesText.text = "x" + current;
        }

        // Update heart icons if used
        if (lifeIcons != null && lifeIcons.Length > 0)
        {
            for (int i = 0; i < lifeIcons.Length; i++)
            {
                if (lifeIcons[i] == null) continue;

                bool isFull = i < current;
                lifeIcons[i].color = isFull ? fullColor : emptyColor;
            }
        }
    }
}
