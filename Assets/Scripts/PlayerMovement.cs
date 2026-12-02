
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 6f;
    public float rotationSpeed = 120f;

    private Rigidbody rb;
    private float vertical;
    private float horizontal;
    private bool jumpPressed;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        vertical = Input.GetAxisRaw("Vertical");
        horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpPressed = true;
        }
    }

    void FixedUpdate()
    {
        float currentSpeed = Input.GetKey(KeyCode.LeftShift)
            ? runSpeed : moveSpeed;

        // Rotate left and right
        float rotation = horizontal * rotationSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, rotation, 0f));

        // Move forward and backward
        Vector3 movement = transform.forward * vertical;

        rb.MovePosition(
            rb.position + movement * currentSpeed * Time.fixedDeltaTime
        );

        if (jumpPressed)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            jumpPressed = false;
        }
    }

    public void MoveForward()
    {
        vertical = 1f;
    }

    public void MoveBackward()
    {
        vertical = -1f;
    }

    public void RotateLeft()
    {
        horizontal = -1f;
    }

    public void RotateRight()
    {
        horizontal = 1f;
    }

    public void StopVertical()
    {
        vertical = 0f;
    }

    public void StopHorizontal()
    {
        horizontal = 0f;
    }

    public void Jump()
    {
        if (isGrounded)
            jumpPressed = true;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}
