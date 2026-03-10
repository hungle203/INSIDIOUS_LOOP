using System.Collections;
using UnityEngine;
using TMPro;

public class DemonDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [TextArea(2, 5)]
    public string[] sentences;

    public float typingSpeed = 0.05f;
    public float delayBetweenSentences = 1f;

    void Start()
    {
        if (PlayerPrefs.GetInt("FromStart", 0) == 1)
        {
            StartCoroutine(StartDialogue());
        }
        else
        {
            dialoguePanel.SetActive(false);
        }
    }

    IEnumerator StartDialogue()
    {
        dialoguePanel.SetActive(true);

        foreach (string sentence in sentences)
        {
            yield return StartCoroutine(TypeSentence(sentence));
            yield return new WaitForSeconds(delayBetweenSentences);
        }

        yield return new WaitForSeconds(1f);
        dialoguePanel.SetActive(false);
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}