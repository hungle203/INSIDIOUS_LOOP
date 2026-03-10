using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleAutoDoor : MonoBehaviour
{
    public float openAngle = -120f;
    public float openSpeed = 4f;

    private Quaternion closedRot;
    private Quaternion openRot;

    private bool isOpening = false;
    private bool playerNear = false;

    [Header("Door Sound")]
    public AudioSource doorAudio;
    public AudioClip openSound;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);
    }

    void Update()
    {
        // Bấm E để mở
        if (playerNear)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame && !isOpening)
            {
                isOpening = true;

                // Phát âm thanh mở cửa
                if (doorAudio && openSound)
                {
                    doorAudio.PlayOneShot(openSound);
                }
            }
        }

        // Mở cửa
        if (isOpening)
        {
            transform.localRotation = Quaternion.Lerp(
                transform.localRotation,
                openRot,
                Time.deltaTime * openSpeed
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}