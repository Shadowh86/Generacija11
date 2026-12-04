using UnityEngine;

public class Zadatak6Kocka : MonoBehaviour
{
    [SerializeField] private Material crveniMaterial;
    [SerializeField] private AudioClip zvukUdarca;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Pod"))
        {
            GetComponent<Renderer>().material = crveniMaterial;
            audioSource.PlayOneShot(zvukUdarca);
        }

        else
        {
            Debug.Log("Nije pod");
        }
    }
}
