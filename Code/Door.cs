using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Door : MonoBehaviour
{
    public float openAngle = -120f;
    public float openSpeed = 4f;

    public int requiredCoins = 5;
    public bool consumeCoins = false;

    public GameObject hintUI;
    public TextMeshProUGUI hintText;

    private bool playerNear;
    private bool isOpen;

    private Quaternion closedRot;
    private Quaternion openRot;

    public bool isFinalDoor = false;
    public Transform checkpointPoint;

    [Header("Door Sound")]
public AudioSource doorAudio;
public AudioClip openSound;
public AudioClip closeSound;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);

        hintUI.SetActive(false);
    }

    void Update()
    {
        if (playerNear)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                TryInteract();
            }

            UpdateHintText();
        }

        Quaternion target = isOpen ? openRot : closedRot;

        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            target,
            Time.deltaTime * openSpeed
        );
    }

  void TryInteract()
{
    if (isOpen)
    {
        isOpen = false;

        if (doorAudio && closeSound)
            doorAudio.PlayOneShot(closeSound);

        return;
    }

    if (GameManager.Instance.HasEnoughCoins(requiredCoins))
    {
        isOpen = true;

        if (doorAudio && openSound)
            doorAudio.PlayOneShot(openSound);

        if (consumeCoins)
            GameManager.Instance.SpendCoins(requiredCoins);

        if (checkpointPoint != null)
            GameManager.Instance.SetCheckpoint(checkpointPoint.position);

        if (isFinalDoor)
        {
            Invoke(nameof(ShowCredits), 2f);
        }
    }
    else
    {
        hintText.text = "Không đủ xu!";
    }
}

    void ShowCredits()
    {
        GameManager.Instance.StartCredits();
    }

    void UpdateHintText()
    {
        hintUI.SetActive(true);

        if (isOpen)
        {
            hintText.text = "Nhấn E để đóng";
        }
        else
        {
            if (GameManager.Instance.HasEnoughCoins(requiredCoins))
                hintText.text = $"Nhấn E để mở ({requiredCoins} xu)";
            else
                hintText.text = $"Cần {requiredCoins} xu để mở";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            hintUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            hintUI.SetActive(false);
        }
    }
}