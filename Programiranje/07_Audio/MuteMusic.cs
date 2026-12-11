using UnityEngine;
using UnityEngine.InputSystem;

public class MuteMusic : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    bool isMuted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.M].wasPressedThisFrame)
        {
            isMuted = !isMuted;
            audioSource.mute = isMuted; 
        }
    }
}
