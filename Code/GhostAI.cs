using UnityEngine;
using UnityEngine.AI;

public class GhostAI : MonoBehaviour
{
    public float damage = 20f;
    public float attackCooldown = 1f;

    [Header("Chase Settings")]
    public float chaseRange = 10f;
    public float stopDistance = 1.5f;

    [Header("Ghost Sound")]
    public AudioSource ghostAudio;
    public AudioClip ghostSound;

    private Transform player;
    private NavMeshAgent agent;
    private float lastAttackTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }

    // SOUND ZONE

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ghostAudio && ghostSound)
            {
                ghostAudio.clip = ghostSound;
                ghostAudio.loop = true;
                ghostAudio.Play();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ghostAudio)
            {
                ghostAudio.Stop();
            }
        }
    }

    // DAMAGE

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Time.time > lastAttackTime + attackCooldown)
            {
                GameManager.Instance.TakeDamage((int)damage);
                lastAttackTime = Time.time;
            }
        }
    }

    // VÒNG ĐỎ DEBUG

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}