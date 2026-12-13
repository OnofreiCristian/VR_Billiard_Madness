using UnityEngine;

public class BallCollisionTracker : MonoBehaviour
{
    [Header("Points")]
    public int wallHitPoints = 1;
    public int ballHitPoints = 2;

    private float hitCooldown = 0.1f;
    private float lastHitTime = -1f;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.Sleep();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (CompareTag("PocketedBall")) return;

        if (Time.time - lastHitTime < hitCooldown) return;

        if (collision.gameObject.CompareTag("Wall"))
        {
            lastHitTime = Time.time;
            ScoreManager.Instance?.TriggerScore("WallHit");
        }
        else if (collision.gameObject.CompareTag("PoolBall"))
        {
            if (gameObject.GetEntityId() < collision.gameObject.GetEntityId())
            {
                lastHitTime = Time.time;
                ScoreManager.Instance?.TriggerScore("BallHit");
            }
        }
    }
}