using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1;
    [SerializeField] float levelTimer = 15;
    float timer;

    int cointer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.A].isPressed)
        {
            transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }
        if (Keyboard.current[Key.D].isPressed)
        {
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }
        if (Keyboard.current[Key.W].isPressed)
        {
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        }
        if (Keyboard.current[Key.S].isPressed)
        {
            transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);
        }

        timer += Time.deltaTime;
        if(timer >= levelTimer && cointer < 5)
        {
            Debug.Log("luzer");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            cointer++;
            Destroy(other.gameObject);
            if (cointer == 5)
            {
                Debug.Log("Pobjeda");
            }
        }
    }
}
