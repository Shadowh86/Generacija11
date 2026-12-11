using UnityEngine;
using UnityEngine.InputSystem;

public class LookAtObject : MonoBehaviour
{
    public Transform target;
    public float speed = 10;
    public float rotationYSpeed = 10;
    public float rotationXSpeed = 10;

    public Transform camera;


    Vector2 move;
    Vector2 look;

    MeshRenderer meshRenderer;
    Rigidbody rb;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        //camera = Camera.main.transform;
    }

    private void Start()
    {
    }

    //U player input komponenti dodati Unity event i nadodati ovu metodu
    //Behavior je Invoke Unity Events
    public void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    //U player input komponenti dodati Unity event i nadodati ovu metodu
    public void OnJump(InputAction.CallbackContext context)
    {
        rb.AddForce(Vector3.up * 5, ForceMode.Impulse);
    }

    //U player input komponenti dodati Unity event i nadodati ovu metodus
    public void OnLook(InputAction.CallbackContext context)
    {
        look = context.ReadValue<Vector2>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = new Vector3(move.x, 0, move.y);
        transform.Translate(direction * speed * Time.deltaTime);

        transform.Rotate(0f, look.x * rotationXSpeed * Time.deltaTime, 0f);

        rotationYSpeed -= look.y * rotationXSpeed * Time.deltaTime;
        rotationYSpeed = Mathf.Clamp(rotationYSpeed, -80f,80f);


        camera.localRotation = Quaternion.Euler(rotationYSpeed, 0, 0);


    }
    /*
    private void OnMouseEnter()
    {
        meshRenderer.material.color = Color.red;
    }

    private void OnMouseDown()
    {
        meshRenderer.material.color = Color.green;
    }
    */
}
