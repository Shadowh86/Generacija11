using UnityEngine;

public class Zadatak7Meta : MonoBehaviour
{
    [SerializeField] private AudioClip zvukEksplozije;
    [SerializeField] private float minimalnaVelicina = 0.3f;

    public void Smanji(float iznos)
    {
        transform.localScale -= Vector3.one * iznos;

        if(transform.localScale.x < minimalnaVelicina)
        {
            //AudioSource.PlayClipAtPoint(zvukEksplozije, transform.position);
            Destroy(gameObject);
        }
    }
}
