using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner2D : MonoBehaviour
{
    [Header("Platform Pool")]
    [Tooltip("Possible prefabs that can spawn at this location.")]
    public List<GameObject> platformPrefabs = new List<GameObject>();

    [Tooltip("Optional parent for spawned platform. If null, spawns under this spawner.")]
    public Transform platformParent;

    [Tooltip("Spawn immediately on Start.")]
    public bool spawnOnStart = true;

    private GameObject currentInstance;

    private void Awake()
    {
        if (platformParent == null)
            platformParent = transform;
    }

    private void OnEnable()
    {
        if (RunManager.Instance != null)
            RunManager.Instance.RegisterSpawner(this);
    }

    private void OnDisable()
    {
        if (RunManager.Instance != null)
            RunManager.Instance.UnregisterSpawner(this);
    }

    private void Start()
    {
        if (spawnOnStart)
            Respawn();
    }

    public void Respawn()
    {
        if (currentInstance != null)
        {
            Destroy(currentInstance);
            currentInstance = null;
        }

        if (platformPrefabs == null || platformPrefabs.Count == 0)
        {
            Debug.LogWarning($"PlatformSpawner2D on {name} has no prefabs assigned.");
            return;
        }

        int index = Random.Range(0, platformPrefabs.Count);
        GameObject prefab = platformPrefabs[index];

        if (prefab == null)
            return;

        currentInstance = Instantiate(
            prefab,
            transform.position,
            transform.rotation,
            platformParent
        );
    }

    // ----------------------
    // GIZMOS
    // ----------------------
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // Color for idle gizmo
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.5f);

        // Draw a small sphere at the spawn position
        Gizmos.DrawSphere(transform.position, 0.2f);

        // Draw an outline
        Gizmos.color = new Color(0f, 0.7f, 1f, 1f);
        Gizmos.DrawWireSphere(transform.position, 0.25f);

        // Label the spawner (Scene view only)
#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 0.3f, name);
#endif
    }
#endif
}
