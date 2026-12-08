using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoroutineBomb : MonoBehaviour
{
    float detonacija = 3f;
    [SerializeField] AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.B].wasPressedThisFrame)
        {
            StartCoroutine(Bomba());
        }
    }

    IEnumerator Bomba()
    {
        for (int detonacija = 3; detonacija > 0; detonacija--)
        {
            Debug.Log(detonacija);
            yield return new WaitForSeconds(1);
        }
        audioSource.Play();
        
        Debug.Log("Boooom!!");
        yield return new WaitForSeconds(audioSource.clip.length);
        Destroy(gameObject);
    }
}
