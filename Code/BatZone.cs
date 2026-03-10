using UnityEngine;

public class BatZone : MonoBehaviour
{
    public BatEnemy bat; // kéo con dơi vào đây

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bat.Activate();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bat.Deactivate();
        }
    }
}