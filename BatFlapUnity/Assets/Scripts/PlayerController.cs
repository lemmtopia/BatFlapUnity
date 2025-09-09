using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpHeight = 3f;
    [SerializeField] private float delayMove = 1f;

    private bool canMove = false;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Start paused
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0;
    }

    void Update()
    {
        if (canMove)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
            }
        }
        else
        {
            delayMove -= Time.deltaTime;
            if (delayMove <= 0)
            {
                canMove = true;
                rb.gravityScale = 1;
            }
        }
    }
}
