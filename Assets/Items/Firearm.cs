using UnityEngine;

public class VRFirearm : MonoBehaviour
{
    [Header("References")]
    public Transform muzzlePoint;
    public ParticleSystem muzzleFlash;
    public AudioSource audioSource;
    public AudioClip fireSound;

    [Header("Laser")]
    public LineRenderer laserLine;
    public float laserWidth = 0.004f;
    public Color laserColor = Color.red;

    [Header("Bullet tracer")]
    public Material tracerMaterial;
    public float tracerWidth = 0.015f;
    public float tracerDuration = 0.06f;
    public Color tracerColor = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Stats")]
    public int pelletsPerShot = 1;
    public float spreadAngle = 1.5f;
    public float maxRange = 50f;
    public float fireCooldown = 0.2f;

    [Header("Logic")]
    public float impactForce = 15f;
    public string ballHitEventId = "ShotBall";

    [Header("Recoil")]
    public float recoilKickback = 2f;

    private Rigidbody gunRb;
    private float nextFireTime;

    private void Awake()
    {
        gunRb = GetComponent<Rigidbody>();

        if (laserLine != null)
        {
            laserLine.positionCount = 2;
            laserLine.useWorldSpace = true;
            laserLine.startWidth = laserWidth;
            laserLine.endWidth = laserWidth;
            laserLine.startColor = laserColor;
            laserLine.endColor = laserColor;
        }
    }

    private void LateUpdate()
    {
        if (laserLine == null || muzzlePoint == null) return;

        Vector3 start = muzzlePoint.position;
        Vector3 end = Physics.Raycast(start, muzzlePoint.forward, out RaycastHit hit, maxRange)
            ? hit.point
            : start + muzzlePoint.forward * maxRange;

        laserLine.SetPosition(0, start);
        laserLine.SetPosition(1, end);
    }

    public void Fire()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown;

        if (muzzleFlash != null) muzzleFlash.Play();
        if (audioSource != null && fireSound != null) audioSource.PlayOneShot(fireSound);
        if (gunRb != null) gunRb.AddForceAtPosition(-muzzlePoint.forward * recoilKickback, muzzlePoint.position, ForceMode.Impulse);

        for (int i = 0; i < pelletsPerShot; i++)
        {
            Vector3 dir = GetSpreadDirection();
            Vector3 end = muzzlePoint.position + dir * maxRange;

            if (Physics.Raycast(muzzlePoint.position, dir, out RaycastHit hit, maxRange))
            {
                end = hit.point;

                if (hit.rigidbody != null)
                    hit.rigidbody.AddForceAtPosition(dir * impactForce, hit.point, ForceMode.Impulse);

                if (hit.collider.CompareTag("PoolBall"))
                    ScoreManager.Instance?.TriggerScore(ballHitEventId);
            }

            SpawnTracer(muzzlePoint.position, end);
        }
    }

    private void SpawnTracer(Vector3 start, Vector3 end)
    {
        var obj = new GameObject("BulletTracer");
        var lr = obj.AddComponent<LineRenderer>();

        lr.positionCount = 2;
        lr.SetPositions(new[] { start, end });
        lr.useWorldSpace = true;
        lr.startWidth = tracerWidth;
        lr.endWidth = tracerWidth;
        lr.startColor = tracerColor;
        lr.endColor = tracerColor;
        if (tracerMaterial != null) lr.material = tracerMaterial;

        Destroy(obj, tracerDuration);
    }

    private Vector3 GetSpreadDirection()
    {
        Vector2 spread = Random.insideUnitCircle * spreadAngle;
        return muzzlePoint.rotation * Quaternion.Euler(spread.y, spread.x, 0f) * Vector3.forward;
    }
}