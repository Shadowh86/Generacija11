using UnityEngine;

public class Audio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip clip;
    [SerializeField] MeshRenderer meshRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //audioSource.clip = null; //Namjestamo audio clip
        //audioSource.PlayOneShot(clip); //Jednom pustimo audio
                                       //(najcesce je za kratke efekte kao pucanj)
        audioSource.Play(); //Sviraj audio
       // audioSource.Stop(); //Zaustavi
      //  audioSource.Pause(); //Pauziraj
      
        if (audioSource.isPlaying) //Da li audio svira
        {

        }
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
