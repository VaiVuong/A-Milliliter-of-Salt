using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using Unity.VisualScripting;

public class MenuFadeOut : MonoBehaviour
{
    private CanvasRenderer rend;
    public Button startButton;


    void Start()
    {
        rend = GetComponent<CanvasRenderer>();
    }

    IEnumerator FadeOut()
    {
        for (float f = 1f; f>= -0.05f; f -= 0.05f)
        {
            rend.SetAlpha(Mathf.Clamp01(f));
            yield return new WaitForSeconds(0.05f);
        }
        gameObject.SetActive(false);
    }
    public void startFading()
    {
        if (startButton != null)
        {
            startButton.interactable = false;
        }
        StartCoroutine("FadeOut");
    }
}
