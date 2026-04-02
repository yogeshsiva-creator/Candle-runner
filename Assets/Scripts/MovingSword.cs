using UnityEngine;

public class MovingSword : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float moveRange = 2.5f;

    private float startX;
    private bool movingRight = true;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        MoveSideToSide();
    }

    void MoveSideToSide()
    {
        float newX = transform.position.x;

        if (movingRight)
        {
            newX += moveSpeed * Time.deltaTime;
            if (newX >= startX + moveRange)
                movingRight = false;
        }
        else
        {
            newX -= moveSpeed * Time.deltaTime;
            if (newX <= startX - moveRange)
                movingRight = true;
        }

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }
}