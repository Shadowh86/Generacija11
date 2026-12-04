using UnityEngine;
using UnityEngine.InputSystem;

// Napravi skriptu Meta s metodom Smanji(float iznos) i skriptu Kugla koja pri sudaru pozove tu metodu s iznosom zapisanima u
// [SerializeField] private float. Kad meta postane premala, uništi je i pusti zvuk eksplozije pomoću AudioSource.PlayClipAtPoint.
public class Zadatak7 : MonoBehaviour
{
    [SerializeField] private GameObject kuglaPrefab;

    private void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            Instantiate(kuglaPrefab, transform.position, Quaternion.identity);
        }
    }
}
