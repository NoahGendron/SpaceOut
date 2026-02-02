using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public LayerMask groundLayers;

    public int groundContacts = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayers) != 0)
        {
            groundContacts++;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayers) != 0)
        {
            groundContacts--;
        }
    }
}
