using UnityEngine;

public class BossMovement : MonoBehaviour
{
    private float moveSpeed;
    private bool moveRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveSpeed = 5f;
        moveRight = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x > 7f)
        {
            moveRight = false;
        }
        else if(transform.position.x < -7f)
        {
            moveRight = true;
        }

        if(moveRight)
        {
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
        }
        else
        {
            transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);
        }
    }
}
