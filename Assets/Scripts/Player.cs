using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator playerAnimator;
    private float speed = 6f;

    private Vector2 lastMoveInput = Vector2.down; // hướng mặc định ban đầu

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector2 moveInput = new Vector2(horizontal, vertical);

        rb.linearVelocity = moveInput.normalized * speed;

        // Chỉ cập nhật lastMoveInput khi thực sự đang di chuyển
        if (moveInput != Vector2.zero)
        {
            lastMoveInput = moveInput.normalized;
        }

        AnimationForPlayer(moveInput);
    }

    void AnimationForPlayer(Vector2 moveInput)
    {
        Vector2 animInput = moveInput != Vector2.zero ? moveInput : lastMoveInput;

        // playerAnimator.SetFloat("Xinput", animInput.x);
        // playerAnimator.SetFloat("Yinput", animInput.y);
    }
}