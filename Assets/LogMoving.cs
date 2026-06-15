using UnityEngine;

public class LogMoving : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    Vector3 valueToMove = new Vector3(0, 0, 0.6f);
    bool movingForward = true;

    void Update()
    {
        MoveLog();
    }

    private void MoveLog()
    {
        float movement = transform.localPosition.z;

        if (movingForward)
        {
            transform.localPosition += valueToMove;

            if (movement >= 659f)
            {
                movingForward = false;
            }
        }
        else
        {
            transform.localPosition -= valueToMove;

            if (movement <= 644f)
            {
                movingForward = true;
            }
        }
    }


}
