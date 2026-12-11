using UnityEngine;

public class MjenjanjeBojeIScale : MonoBehaviour
{
    Material materijalNaObjektu;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        materijalNaObjektu = GetComponent<MeshRenderer>().material;    
    }

   public void ChangeScaleAndColor(Color color, Vector3 objectScale)
    {
        materijalNaObjektu.color = color;
        transform.localScale = objectScale;
    }
}
