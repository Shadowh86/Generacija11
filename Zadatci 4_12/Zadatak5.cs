using UnityEngine;
using UnityEngine.InputSystem;

// Napravi igrača koji se kreće na WASD brzinom zadanom preko [SerializeField] i koristi Time.deltaTime
// Ako igrač izađe izvan raspona od -10 do 10 po X ili Z osi, vrati ga na poziciju (0, 0, 0).
public class Zadatak5 : MonoBehaviour
{
    [SerializeField] private float brzina = 5f;
    [SerializeField] private float granica = 10f;

    private void Update()
    {
        Vector3 smjer = Vector3.zero;

        if (Keyboard.current[Key.W].isPressed) smjer += Vector3.forward;
        if (Keyboard.current[Key.S].isPressed) smjer += Vector3.back;
        if (Keyboard.current[Key.A].isPressed) smjer += Vector3.left;
        if (Keyboard.current[Key.D].isPressed) smjer += Vector3.right;

        transform.Translate(smjer * brzina * Time.deltaTime, Space.World);

        Vector3 p = transform.position;

        if(p.x < -granica || p.x > granica || p.z < -granica || p.z > granica)
        {
            transform.position = Vector3.zero;
        }
    }
}
