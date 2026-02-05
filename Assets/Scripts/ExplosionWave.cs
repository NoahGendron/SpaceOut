using UnityEngine;

public class ExplosionWave2D : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 4f;

    private void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (RunManager.Instance != null)
            {
                RunManager.Instance.OnPlayerDeath();
            }
        }
    }
}
