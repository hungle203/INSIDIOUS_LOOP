using UnityEngine;

public class EyeChaser : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 999;

    private Transform player;
    private bool isChasing = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        gameObject.SetActive(false); // ẩn ban đầu
    }

    void Update()
    {
        if (!isChasing || player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;

        transform.position += direction * speed * Time.deltaTime;
        transform.LookAt(player);
    }

    public void StartChase()
    {
        gameObject.SetActive(true);
        isChasing = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.TakeDamage(damage);
        }
    }
}