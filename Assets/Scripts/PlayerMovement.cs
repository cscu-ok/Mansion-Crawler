using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3.5f;
    private Vector2 inputMovement;
    private Animator animator;
    private Rigidbody rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        rb.constraints |= RigidbodyConstraints.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        inputMovement.x = Input.GetAxisRaw("Horizontal");
        inputMovement.y = Input.GetAxisRaw("Vertical");

        bool isWalking = inputMovement.x != 0 || inputMovement.y != 0;
        animator.SetBool("isWalking", isWalking);
    }

    void FixedUpdate()
    {
        if (inputMovement.x > 0) rb.MoveRotation(Quaternion.Euler(0f, 270f, 0f));
        else if (inputMovement.x < 0) rb.MoveRotation(Quaternion.Euler(0f, 90f, 0f));
        else if (inputMovement.y > 0) rb.MoveRotation(Quaternion.Euler(0f, 180f, 0f));
        else if (inputMovement.y < 0) rb.MoveRotation(Quaternion.Euler(0f, 0f, 0f));

        Vector3 moveDirection = (Vector3.right * inputMovement.x + Vector3.forward * inputMovement.y).normalized;
        Vector3 velocity = moveDirection * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }
}
