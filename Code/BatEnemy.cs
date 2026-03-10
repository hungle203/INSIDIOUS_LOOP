using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BatEnemy : MonoBehaviour
{
    public float flySpeed = 6f;
    public float dashSpeed = 20f;
    public float dashDistance = 2f;
    public float dashCooldown = 2f;
    public float stunDuration = 1.5f;
    public float pushForce = 8f;
    public int damage = 10;

    private Transform player;
    private Rigidbody rb;

    private bool isActive = false;
    private bool isStunned = false;
    private float lastDashTime;

    [Header("Audio")]
public AudioSource audioSource;
public AudioClip wingFlapSound;
public AudioClip hitPlayerSound;

public float flapInterval = 0.4f;
private float flapTimer;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        if (!isActive || player == null) return;
        if (isStunned) return;

        Vector3 direction = (player.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, player.position);

        // Xoay mặt về player
        Quaternion lookRot = Quaternion.LookRotation(direction);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, lookRot, 10f * Time.fixedDeltaTime));

        // Dash nếu đủ gần
        if (distance <= dashDistance && Time.time > lastDashTime + dashCooldown)
        {
            lastDashTime = Time.time;
           rb.linearVelocity = direction * dashSpeed;
        }
        else
        {
           rb.linearVelocity = direction * flySpeed;
        }

        // Wing flap sound
flapTimer -= Time.fixedDeltaTime;

if (flapTimer <= 0f && wingFlapSound != null)
{
    audioSource.PlayOneShot(wingFlapSound);
    flapTimer = flapInterval;
}
    }

    // ================= PUSH BACK =================

    public void PushBack(Vector3 direction)
    {
        if (isStunned) return;

        isStunned = true;

        rb.linearVelocity = Vector3.zero;   // reset lực cũ
        rb.AddForce(direction * pushForce, ForceMode.Impulse);

        Invoke(nameof(RecoverFromStun), stunDuration);
    }

    void RecoverFromStun()
    {
        rb.linearVelocity = Vector3.zero;
        isStunned = false;
    }

    // ================= DAMAGE =================

   private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        if (hitPlayerSound != null)
            audioSource.PlayOneShot(hitPlayerSound);

        GameManager.Instance?.TakeDamage(damage);
        BlindEffect.Instance?.ShowBlindEffect();
    }
}

    // ================= ACTIVATE =================

    public void Activate()
    {
        isActive = true;
    }

    public void Deactivate()
    {
        isActive = false;
        rb.linearVelocity = Vector3.zero;
    }
}