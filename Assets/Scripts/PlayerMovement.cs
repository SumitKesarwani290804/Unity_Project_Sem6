using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float jumpForce; // HIGH jump
    [SerializeField] private LayerMask GroundLayer;
    [SerializeField] private LayerMask WallLayer;

    private Rigidbody2D body;
    private Animator animator;
    private BoxCollider2D boxCollider;
    private float WallJumpCoolDown;
    private float HorizontalInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        HorizontalInput = Input.GetAxis("Horizontal");

        // ✅ Horizontal movement
        body.linearVelocity = new Vector2(HorizontalInput * speed, body.linearVelocity.y);

        // Flip player
        if (HorizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if (HorizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);


        // Animator parameters
        animator.SetBool("Run", HorizontalInput != 0 && isGrounded());
        animator.SetBool("Grounded", isGrounded());

        print(onWall());

        //Wall jump logic
        if (WallJumpCoolDown > 0.2f)
        {
            if (onWall() && !isGrounded() && HorizontalInput != 0)
            {
                // wall slide
                body.gravityScale = 0;
                body.linearVelocity = new Vector2(0, 0);
            }
            else
            {
                body.gravityScale = 4;
                body.linearVelocity = new Vector2(HorizontalInput * speed, body.linearVelocity.y);
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
        }
        else
        {
            WallJumpCoolDown += Time.deltaTime;
        }

    }

    private void Jump()
    {
        if (isGrounded())
        {
            // ✅ Use velocity instead of linearVelocity
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            animator.SetTrigger("Jump");
        }
        else if (onWall() && !isGrounded())
        {
            if (HorizontalInput == 0)
            {
                body.linearVelocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 10, 0);
                transform.localScale = new Vector3(-Mathf.Sign(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                body.linearVelocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 3, 6);
            }
            WallJumpCoolDown = 0f;
        }
    }

    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0f,
            Vector2.down,
            0.1f,
            GroundLayer
        );
        return raycastHit.collider != null;
    }

    private bool onWall()
    {
        float direction = Mathf.Sign(transform.localScale.x);

        RaycastHit2D hit = Physics2D.Raycast(
            boxCollider.bounds.center,
            new Vector2(direction, 0),
            0.3f,
            WallLayer
        );

        return hit.collider != null;
    }


    public bool canAttack()
    {
        return HorizontalInput == 0 && isGrounded() && !onWall();
    }

}

