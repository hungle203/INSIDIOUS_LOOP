using UnityEngine;

public class CreditRoll : MonoBehaviour
{
    public float speed = 40f;

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.unscaledDeltaTime);
    }
}