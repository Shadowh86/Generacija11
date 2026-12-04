using UnityEngine;
using UnityEngine.InputSystem;

// Na tipku space pusti zvuk pomoću PlayOneShot, a clip postavi preko
// [SerializeField] private AudioClip.
// Debug.Log("Pusti zvuk");

public class Zadatak3 : MonoBehaviour
{
    [SerializeField] private AudioClip zvuk;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Keyboard.current == null || audioSource == null) return;

        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            audioSource.PlayOneShot(zvuk);
        }
    }
}
