using UnityEngine;

public class IncreaseVolume : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip volumeClip;
    [SerializeField] float volumeOffset = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource.clip = volumeClip;
        audioSource.loop = true;
        audioSource.volume = 0;
        audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (audioSource.volume < 1f)
        {
            audioSource.volume += Time.deltaTime / volumeOffset;
        }

    }
}
