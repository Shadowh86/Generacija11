using System.Diagnostics.Metrics;
using UnityEngine;
using UnityEngine.InputSystem;

public class DecreaseVolume : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip audioClip;

    float timer;
    float counter = 2;
    bool shouldVolumeReduce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource.clip = audioClip;
        audioSource.Play();
        audioSource.loop = true;
        audioSource.volume = 1.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.S].wasPressedThisFrame )
        {
            shouldVolumeReduce = true;
            
        }

        if(shouldVolumeReduce && audioSource.isPlaying)
        {
            audioSource.volume -= Time.deltaTime / counter;

            if(audioSource.volume == 0f)
            {
                audioSource.Stop();
                shouldVolumeReduce=false;
            }

        }
    }
}
