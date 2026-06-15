using UnityEngine;

public class Door : MonoBehaviour
{
    Animator myAnimator;
    bool isOpen = false;
    bool isLocked = true;

    void Start()
    {
        myAnimator = GetComponentInParent<Animator>();
    }

    public void Unlock()
    {
        isLocked = false;
        Debug.Log("Door unlocked");
    }

    public void Interact()
    {
        if (isLocked) return;

        if (myAnimator != null)
        {
            if (!isOpen)
            {
                myAnimator.SetTrigger("Door Open R");
            }
            else
            {
                myAnimator.SetTrigger("Door Close R");
            }

            isOpen = !isOpen;
        }
    }
}