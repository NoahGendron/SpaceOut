using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class VictoryZone2D : MonoBehaviour
{
    [Tooltip("Tag of the player object.")]
    public string playerTag = "Player";

    [Tooltip("Optional name of the next scene. If empty, loads next in build index.")]
    public string nextSceneName = "";

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        if (RunManager.Instance != null)
        {
            RunManager.Instance.OnReachedGoal(nextSceneName);
        }
    }
}
