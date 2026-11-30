using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuFadeIn : MonoBehaviour
{
    private CanvasGroup optionsGroup;
    public void Start()
    {
        optionsGroup = GetComponent<CanvasGroup>();
        optionsGroup.alpha = 0f;
    }

    IEnumerator FadeIn()
    { 
        for (float f = 0.03f; f <= 1; f += 0.03f)
        {
            optionsGroup.alpha = Mathf.Clamp01(f);
            yield return new WaitForSeconds(0.05f);
        }
        optionsGroup.alpha = 1f;
    }
    public void startFading()
    {
        StartCoroutine(FadeIn());
    }
}
