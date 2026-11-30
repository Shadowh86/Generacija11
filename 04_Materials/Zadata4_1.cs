using UnityEngine;

public class Zadata4_1 : MonoBehaviour
{
    /*
     * Kroz kod dohvatimo materijal i promjenimo boju u crnu
     */

    Material metal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        metal = GetComponent<Renderer>().material;
        metal.color = Color.black;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
