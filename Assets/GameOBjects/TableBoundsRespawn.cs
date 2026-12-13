using UnityEngine;

public class TableBoundsRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    [Tooltip("Random horizontal spread so multiple balls don't stack on top of each other")]
    public float spawnRadius = 0.15f;
    [Tooltip("Caps horizontal speed on respawn so a launched ball doesn't immediately fly off again")]
    public float maxRespawnSpeed = 4.0f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PoolBall")) return;

        // Add a small random X/Z offset around RespawnPoint so balls never stack
        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
        Vector3 targetPos = respawnPoint.position + new Vector3(randomOffset.x, 0f, randomOffset.y);
        other.transform.position = targetPos;

        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Keep horizontal momentum (X and Z), but zero out vertical (Y) fall/bounce speed
            Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            // Prevent ultra-fast shots from instantly flying off the opposite rail
            if (horizontalVel.magnitude > maxRespawnSpeed)
            {
                horizontalVel = horizontalVel.normalized * maxRespawnSpeed;
            }

            rb.linearVelocity = horizontalVel;
        }
    }
}