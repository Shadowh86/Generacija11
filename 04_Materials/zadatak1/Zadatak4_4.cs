using UnityEngine;

public class Zadatak4_4 : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        GetComponent<MeshRenderer>().material = 
            other.GetComponent<MeshRenderer>().material;
    }



}
