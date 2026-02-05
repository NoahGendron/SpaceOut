using UnityEngine;

public class IsUngrabbable : MonoBehaviour
{
    [Header("Assign the aura prefab here")]
    public GameObject ungrabAuraPrefab;

    public bool lockItemInPlace = true; 

    private Rigidbody2D _rb; 

    private void Start()
    {
        // Force tag to Untagged
        gameObject.tag = "Untagged";
        _rb = transform.GetComponent<Rigidbody2D>();

        if (lockItemInPlace)
            _rb.constraints = RigidbodyConstraints2D.FreezeAll; 

        if (ungrabAuraPrefab != null)
        {
            GameObject aura = Instantiate(
                ungrabAuraPrefab,
                transform.position,
                Quaternion.identity,
                transform
            );
        }
        else
        {
            Debug.LogWarning("No prefab found bruh", this);
        }
    }
}
