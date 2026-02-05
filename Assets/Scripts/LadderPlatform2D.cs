using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LadderPlatform2D : MonoBehaviour
{
    [Tooltip("Tag of the player object.")]
    public string playerTag = "Player";

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        var controller = other.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.SetLadderZone(true);   // entering ladder zone
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        var controller = other.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.SetLadderZone(false);  // leaving one ladder
        }
    }
}
