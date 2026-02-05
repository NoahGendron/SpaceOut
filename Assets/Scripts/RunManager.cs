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

    [Header("Game Over")]
    [Tooltip("If not empty, this scene will be loaded when the player loses all lives.")]
    public string gameOverSceneName = "MainMenu";

    [Tooltip("If true and gameOverSceneName is empty, reloads the current scene on game over.")]
    public bool reloadSceneOnGameOver = true;

    [Header("Tagged Reset Objects")]
    [Tooltip("All GameObjects with this tag will be reset to their original position/rotation each attempt.")]
    public string resettableTag = "Resettable";

    [Header("Debug")]
    [SerializeField] private int currentLives;

    public int CurrentLives => currentLives;
    public int MaxLives => maxLives;

    public System.Action<int, int> OnLivesChanged;

    private Rigidbody2D playerRb;
    private readonly List<PlatformSpawner2D> spawners = new();

    // Cached resettable objects
    private readonly List<Transform> resettableTransforms = new();
    private readonly List<Vector3> resettablePositions = new();
    private readonly List<Quaternion> resettableRotations = new();
    private readonly List<Rigidbody2D> resettableBodies = new();

    private bool resettableCached = false;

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
        // Cache resettable objects once at the beginning
        CacheResettableObjects();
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
        ScreenFader.FadeIn(.3f);

        currentLives = maxLives;
        NotifyLivesChanged();
        ResetAttempt();
    }

    private void ResetAttempt()
    {
        // 1) Reset player position & velocity
        if (playerSpawnPoint != null && playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;

            playerRb.position = playerSpawnPoint.position;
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

        // 3) Restart explosion for this attempt
        if (ExplosionSpawner.Instance != null)
        {
            ExplosionSpawner.Instance.StartExplosionForRun();
        }

        // 4) Reset all tagged objects to their original transforms
        ResetTaggedObjects();
    }

    public void OnPlayerDeath()
    {
        ScreenFader.FadeSequence(.1f, .1f, .3f);

        currentLives--;
        NotifyLivesChanged();

        if (currentLives > 0)
        {
            ResetAttempt();
        }
        else
        {
            // --- GAME OVER LOGIC ---
            if (!string.IsNullOrEmpty(gameOverSceneName))
            {
                SceneManager.LoadScene(gameOverSceneName);
            }
            else if (reloadSceneOnGameOver)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else
            {
                Debug.Log("[RunManager] Game Over reached, but no scene reload configured.");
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

    private void NotifyLivesChanged()
    {
        OnLivesChanged?.Invoke(currentLives, maxLives);
    }

    // --------- RESETTABLE OBJECT LOGIC ---------

    private void CacheResettableObjects()
    {
        resettableTransforms.Clear();
        resettablePositions.Clear();
        resettableRotations.Clear();
        resettableBodies.Clear();

        if (string.IsNullOrEmpty(resettableTag))
        {
            resettableCached = true;
            return;
        }

        GameObject[] objs = GameObject.FindGameObjectsWithTag(resettableTag);
        foreach (var go in objs)
        {
            if (go == null) continue;

            Transform t = go.transform;
            resettableTransforms.Add(t);
            resettablePositions.Add(t.position);
            resettableRotations.Add(t.rotation);

            Rigidbody2D body = go.GetComponent<Rigidbody2D>();
            resettableBodies.Add(body);
        }

        resettableCached = true;
    }

    private void ResetTaggedObjects()
    {
        if (!resettableCached)
        {
            CacheResettableObjects();
        }

        for (int i = 0; i < resettableTransforms.Count; i++)
        {
            Transform t = resettableTransforms[i];
            if (t == null) continue;

            t.position = resettablePositions[i];
            t.rotation = resettableRotations[i];

            Rigidbody2D body = resettableBodies[i];
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }
        }
    }
}
