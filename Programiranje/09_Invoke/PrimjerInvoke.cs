using UnityEngine;
using UnityEngine.InputSystem;

public class PrimjerInvoke : MonoBehaviour
{
    int counter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Invoke("InvokePrimjer", 1);
        // Invoke(nameof(InvokePrimjer), 1);
        InvokeRepeating(nameof(InvokePrimjer), 2, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            CancelInvoke(nameof(InvokePrimjer));
        }
    }

    void InvokePrimjer()
    {
        counter++;

        if(counter == 3)
        {
            CancelInvoke(nameof(InvokePrimjer));

        }

        Debug.Log("Invoke");
    }
}
