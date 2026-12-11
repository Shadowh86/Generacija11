using UnityEngine;
using UnityEngine.InputSystem;

public class Zadatak4_2 : MonoBehaviour
{
    public Material[] materijaliKojeCuMjenjati;
    Material materijalNaModelu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        materijalNaModelu = GetComponent<MeshRenderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
        {
            materijalNaModelu.color = materijaliKojeCuMjenjati[0].color;
        }

        if (Keyboard.current[Key.Digit2].wasPressedThisFrame)
        {
            materijalNaModelu.color = materijaliKojeCuMjenjati[1].color;

        }

        if (Keyboard.current[Key.Digit3].wasPressedThisFrame)
        {
            materijalNaModelu.color = materijaliKojeCuMjenjati[2].color;

        }
    }
}
