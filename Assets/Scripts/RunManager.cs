using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Player")]
    [Tooltip("Reference to the player character (root object with CharacterController).")]
    public CharacterController player;

    [Tooltip("Where the player respawns at the start of each attempt.")]
    public Transform playerSpawnPoint;

    [Header("Run Settings")]
    [Tooltip("How many lives the player has for this level/run.")]
    public int maxLives = 3;

    [Tooltip("If true, reloads the whole scene when lives reach 0.")]
    public bool reloadSceneOnGameOver = true;

    [Header("Debug")]
    [SerializeField] private int currentLives;

    // >>> ADDED: public read-only access + event for UI
    public int CurrentLives => currentLives;
    public int MaxLives => maxLives;

    public System.Action<int, int> OnLivesChanged; // (current, max)
    // <<<

    private Rigidbody2D playerRb;
    private readonly List<PlatformSpawner2D> spawners = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (player == null)
        {
            Debug.LogError("RunManager: Player reference is missing.", this);
            return;
        }

        playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb == null)
        {
            Debug.LogError("RunManager: Player has no Rigidbody2D.", player);
        }
    }

    private void Start()
    {
        StartNewRun();
    }

    public void RegisterSpawner(PlatformSpawner2D spawner)
    {
        if (!spawners.Contains(spawner))
            spawners.Add(spawner);
    }

    public void UnregisterSpawner(PlatformSpawner2D spawner)
    {
        spawners.Remove(spawner);
    }

    public void StartNewRun()
    {
        currentLives = maxLives;
        NotifyLivesChanged(); // <<< ADDED
        ResetAttempt();
    }

    private void ResetAttempt()
    {
        // 1) Reset player position & velocity
        if (playerSpawnPoint != null && playerRb != null)
        {
            // Debug log to confirm this actually runs
            Debug.Log($"[RunManager] ResetAttempt → teleport player to {playerSpawnPoint.position}");

            // Zero out velocity
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;

            // Teleport using Rigidbody2D (more reliable than transform for physics objects)
            playerRb.position = playerSpawnPoint.position;

            // For rotation in 2D, use rb rotation; we still set the transform for visuals
            playerRb.SetRotation(playerSpawnPoint.rotation.eulerAngles.z);
            player.transform.rotation = playerSpawnPoint.rotation;
        }
        else
        {
            if (playerSpawnPoint == null)
                Debug.LogError("[RunManager] ResetAttempt called but playerSpawnPoint is NULL.", this);
            if (playerRb == null)
                Debug.LogError("[RunManager] ResetAttempt called but playerRb is NULL.", this);
        }

        // 2) Reroll all platforms
        foreach (var spawner in spawners)
        {
            if (spawner != null)
                spawner.Respawn();
        }
    }

    public void OnPlayerDeath()
    {
        currentLives--;
        NotifyLivesChanged(); // <<< ADDED

        if (currentLives > 0)
        {
            ResetAttempt();
        }
        else
        {
            if (reloadSceneOnGameOver)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    public void OnReachedGoal(string nextSceneName = "")
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentIndex + 1);
        }
    }

    // >>> ADDED helper
    private void NotifyLivesChanged()
    {
        OnLivesChanged?.Invoke(currentLives, maxLives);
    }
    // <<<
}
