using UnityEngine;

public class ClosePaper : MonoBehaviour
{
    public GameObject paperUI;

    public void Close()
    {
        paperUI.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }
}