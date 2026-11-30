using UnityEngine;

public class Zadatak4_5 : MonoBehaviour
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision other)
    {
        
        if(other.gameObject.GetComponent<MeshRenderer>().material.color
            == GetComponent<MeshRenderer>().material.color)
        {
            other.collider.isTrigger = true;
        }
    }
    
    private void OnTriggerExit(Collider djuro)
    {
        djuro.isTrigger = false;
    }
}
