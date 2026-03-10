using UnityEngine;

public class ThornWiggle : MonoBehaviour
{
    public float speed = 2f;
    public float amount = 0.05f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float noiseX = Mathf.PerlinNoise(Time.time * speed, 0f) - 0.5f;
        float noiseY = Mathf.PerlinNoise(0f, Time.time * speed) - 0.5f;

        transform.localPosition = startPos + new Vector3(noiseX, noiseY, 0) * amount;
    }
}