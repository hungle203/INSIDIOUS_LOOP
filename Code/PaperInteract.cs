using UnityEngine;

public class PaperInteract : MonoBehaviour
{
    [SerializeField] private GameObject paperUI;
    [SerializeField] private GameObject hintUI;

    private bool isOpen = false;

    public void ShowHint(bool show)
    {
        if (!isOpen)
            hintUI.SetActive(show);
    }

    public void Interact()
    {
        if (isOpen) return;

        isOpen = true;

        paperUI.SetActive(true);
        hintUI.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void ClosePaper()
    {
        isOpen = false;

        paperUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
    }
}