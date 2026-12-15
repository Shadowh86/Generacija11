using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementInput : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationXSpeed = 5f;
    [SerializeField] float rotationYSpeed;
    [SerializeField] float jumpForce = 2;
    [SerializeField] Transform cameraPivot;
    Rigidbody rb;

    Vector2 move;
    Vector2 look;

    bool isGrounded = true;

    public void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        look = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;

        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Vector3 direction = new Vector3(move.x, 0, move.y);
        transform.Translate(direction * moveSpeed *  Time.deltaTime);

        transform.Rotate(0, look.x * rotationXSpeed * Time.deltaTime, 0);

        rotationYSpeed -= look.y * rotationXSpeed * Time.deltaTime;
        rotationYSpeed = Mathf.Clamp(rotationYSpeed, -90, 90);

        cameraPivot.localRotation = Quaternion.Euler(rotationYSpeed, 0, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        isGrounded = true;
    }
}
