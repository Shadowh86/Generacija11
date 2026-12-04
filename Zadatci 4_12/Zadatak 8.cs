using UnityEngine;
using UnityEngine.InputSystem;

// Napravi scenu s kockama koje padaju (zadatak 6) i na tipku P pauziraj i nastavi igru pomoću Time.timeScale,
// tako da se pri pauzi pauzira i pozadinska glazba, a pri nastavku nastavi
public class Zadatak8 : MonoBehaviour
{
    [SerializeField] private AudioClip glazba;

    private AudioSource audioSource;
    private bool pauzirano = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = glazba;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current[Key.P].wasPressedThisFrame)
        {
            if(pauzirano)
            {
                Time.timeScale = 1;
                audioSource.UnPause();
                pauzirano = false;
            }

            else
            {
                Time.timeScale = 0;
                audioSource.Pause();
                pauzirano = true;
            }
        }
    }
}
