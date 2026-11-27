using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] private Animator anim;
    private bool isOpen = false;

    public void ClickBin()
    {
        isOpen = !isOpen;
        anim.SetBool("isOpen", isOpen);
    }
}
