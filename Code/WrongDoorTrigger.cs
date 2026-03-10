using UnityEngine;

public class WrongDoorTrigger : MonoBehaviour
{
    public EyeChaser eye;   // kéo con mắt vào đây

    [Header("JumpScare Sound")]
    public AudioSource audioSource;
    public AudioClip jumpscareSound;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;

            // phát âm thanh jumpscare
            if (audioSource && jumpscareSound)
            {
                audioSource.PlayOneShot(jumpscareSound);
            }

            eye.StartChase();
        }
    }
}