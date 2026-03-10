using UnityEngine;

public class GhostSoundZone : MonoBehaviour
{
    public AudioSource ghostAudio;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ghostAudio.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ghostAudio.Stop();
        }
    }
}