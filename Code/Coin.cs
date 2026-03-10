using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Coin Value")]
    public int value = 1;

    [Header("Rotate Settings")]
    public float rotateSpeed = 200f;

    [Header("Float Settings")]
    public float floatHeight = 0.2f;
    public float floatSpeed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Quay đồng xu
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);

        // Hiệu ứng lơ lửng
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoin(value);
            }

            Destroy(gameObject);
        }
    }
}