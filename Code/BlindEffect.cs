using UnityEngine;
using UnityEngine.UI;

public class BlindEffect : MonoBehaviour
{
    public static BlindEffect Instance;

    public Image blindImage;
    public float fadeSpeed = 2f;

    void Awake()
    {
        Instance = this;
    }

    public void ShowBlindEffect()
    {
        StopAllCoroutines();
        StartCoroutine(FadeBlind());
    }

    System.Collections.IEnumerator FadeBlind()
    {
        Color c = blindImage.color;
        c.a = 0.8f;
        blindImage.color = c;

        yield return new WaitForSeconds(0.3f);

        while (blindImage.color.a > 0)
        {
            c = blindImage.color;
            c.a -= Time.deltaTime * fadeSpeed;
            blindImage.color = c;
            yield return null;
        }
    }
}