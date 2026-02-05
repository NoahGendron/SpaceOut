using UnityEngine;
using System.Collections;

public class ExplosionSpawner : MonoBehaviour
{
    [Header("Explosion Prefab")]
    public GameObject explosionPrefab;   // The moving explosion wave

    [Header("Spawn Settings")]
    [Tooltip("Delay after a run starts before the explosion appears.")]
    public float spawnDelay = 1f;

    [Tooltip("Where the explosion wave should start in world space.")]
    public Vector3 spawnPosition;

    public static ExplosionSpawner Instance;

    private GameObject currentExplosion;
    private Coroutine spawnRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Called by RunManager at the start of each attempt.
    /// Destroys any old explosion and starts a fresh one after spawnDelay.
    /// </summary>
    public void StartExplosionForRun()
    {
        // Stop any previous spawn coroutine
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }

        // Destroy the old explosion instance if it exists
        if (currentExplosion != null)
        {
            Destroy(currentExplosion);
            currentExplosion = null;
        }

        // Start a new coroutine to spawn the explosion after delay
        spawnRoutine = StartCoroutine(SpawnAfterDelay());
    }

    private IEnumerator SpawnAfterDelay()
    {
        if (spawnDelay > 0f)
            yield return new WaitForSeconds(spawnDelay);

        currentExplosion = Instantiate(explosionPrefab, spawnPosition, Quaternion.identity);
        spawnRoutine = null;
    }
}
