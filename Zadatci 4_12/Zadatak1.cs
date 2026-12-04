using UnityEngine;
using UnityEngine.InputSystem;

// Na tipku H sakrij kocku (SetActive(false)), a na tipku J je ponovo prikaži.
// Objekt postavi preko [SerializeField] private GameObject, ne preko public.
public class Zadatak1 : MonoBehaviour
{
    [SerializeField] private GameObject objekt;

    void Update()
    {
        if(Keyboard.current == null) return;

        if (Keyboard.current[Key.H].wasPressedThisFrame)
        {
            objekt.SetActive(false);
        }

        if (Keyboard.current[Key.J].wasPressedThisFrame)
        {
            objekt.SetActive(true);
        }

    }
}
