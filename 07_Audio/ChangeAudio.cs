using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] clips;
    [SerializeField] float delay = 1f;
    float timer;
    bool hasSoundFliped;
    bool hasMusicDied;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource.clip = clips[0];
        audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer > delay && hasMusicDied)
        {
            FlipSound();
            timer = 0f;
        }

        if (Keyboard.current[Key.S].wasPressedThisFrame)
        {
            hasMusicDied = true;
            audioSource.Stop();
        }

    }

    void FlipSound()
    {
        hasSoundFliped = !hasSoundFliped;

        if (hasSoundFliped)
        {
            audioSource.Stop();
            audioSource.clip = clips[1];
            audioSource.Play();
            Debug.Log("Prvi");
        }
        else if (!hasSoundFliped)
        {
            audioSource.Stop();
            audioSource.clip = clips[0];
            audioSource.Play();
            Debug.Log("Drugi");
        }
    }



}
