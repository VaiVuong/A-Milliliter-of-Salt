using System.Collections;
using UnityEngine;

public class StartButton : MonoBehaviour
{
    public Animator titleAnimator;
    private bool titleSlide = false;

    public void titleSlideDown()
    {
        titleSlide = true;
        titleAnimator.SetBool("StartPressed", titleSlide);
    }
}