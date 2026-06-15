using System;
using UnityEngine;
using TMPro;

public class New_Componets : MonoBehaviour
{

    public int Keys = 2;

    int playerScore = 0;

    [SerializeField]
    TextMeshProUGUI scoreText;

    Door currentDoor;

    SoundScript SoundScript;

    KeyCollectable KeyCollectables;

    GameObject currentCollectible;

    Door innerDoor;
    KeyCollectable specialKeyCollectable;
    bool hasSpecialKey = false;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered by: " + other.name + " | tag: " + other.tag);
        if (other.CompareTag("Log"))
        {
            transform.position = new Vector3(492.8757f, 0f, 604.53f);
            Debug.Log("Player teleported back to spawn!");
            return;
        }
        if  (other.CompareTag("Key"))
        {
            KeyCollectables = other.gameObject.GetComponent<KeyCollectable>();
        }
        if  (other.CompareTag("Door") && playerScore >= Keys)
        {
            print("You got all the items!");
        }
        if  (other.CompareTag("Door"))
        {
            currentDoor = other.GetComponentInParent<Door>();
            Debug.Log("Door found: " + currentDoor);

            if (playerScore >= Keys && currentDoor != null)
            {
                currentDoor.Unlock();
                Debug.Log("Unlock called");
            }
        
        }
        if (other.CompareTag("SpecialKey"))
        {
            specialKeyCollectable = other.gameObject.GetComponent<KeyCollectable>();
        }
        if (other.CompareTag("InnerDoor"))
        {
            innerDoor = other.GetComponentInParent<Door>();
            Debug.Log("Inner door found: " + innerDoor);
        }

    }

        void OnCollisionEnter(Collision collision)
    {
        print("碰撞了! collided detected!" + collision.gameObject.name);
        // if (collision.gameObject.CompareTag("Log"))
        // {
        //     transform.position = new Vector3(492.8757f, -7.94f, 604.53f);
        //     print("Player teleported back to spawn!");
        // }
        if(collision.gameObject.tag.Contains("Key"))
        {
            currentCollectible = collision.gameObject;
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "Score: " + playerScore;
    }
    
    void OnInteract()
    {
        Debug.Log("Before door check -> score: " + playerScore + " / required: " + Keys);
        Debug.Log("currentDoor is null? " + (currentDoor == null));

        if  (KeyCollectables != null)
        {
            playerScore += KeyCollectables.collectibleScore;
            scoreText.text = "Score: " + playerScore;

            print("Interacted with " + KeyCollectables.name);
            KeyCollectables.Collect();
            print("Player has collected " + playerScore + " points");


            KeyCollectables = null;
            return;
        }
        if  (currentDoor != null)
        {
            Debug.Log("playerScore = " + playerScore + ", Keys = " + Keys + ", currentDoor = " + currentDoor);
            if (playerScore >= Keys)
            {
                currentDoor.Unlock();
                Debug.Log("Unlock called");
                currentDoor.Interact();
            }
            else
            {
                print("Door is locked. Collect 2 keys first.");
            }
        }
        if (specialKeyCollectable != null)
        {
            hasSpecialKey = true;
            print("Special key collected!");
            specialKeyCollectable.Collect();
            specialKeyCollectable = null;
            return;
        }
        if (innerDoor != null)
        {
            if (hasSpecialKey)
            {
                innerDoor.Unlock();
                innerDoor.Interact();
                print("Inner door unlocked!");
            }
            else
            {
                print("You need the special key.");
            }
            return;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Key") && other.gameObject.GetComponent<KeyCollectable>() == KeyCollectables)
        {
            KeyCollectables = null;
        }

        if (other.CompareTag("Door") && other.GetComponentInParent<Door>() == currentDoor)
        {
            currentDoor = null;
        }

        if (other.CompareTag("SpecialKey") && other.gameObject.GetComponent<KeyCollectable>() == specialKeyCollectable)
        {
            specialKeyCollectable = null;
        }

        if (other.CompareTag("InnerDoor") && other.GetComponentInParent<Door>() == innerDoor)
        {
            innerDoor = null;
        }
    }

    void Update()
    {
        
    }
}
