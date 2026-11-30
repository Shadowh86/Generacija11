using UnityEngine;

public class Zadatak4_3 : MonoBehaviour
{
    public GameObject prefabKocke;
    public Material crveni;
    public Material plavi;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0;i < 5; i++)
        {
            Vector3 pozicija = new Vector3(i * 2,0 ,0);
            GameObject kocka = Instantiate(prefabKocke, pozicija, Quaternion.identity);

            if(i % 2 == 0) 
            {
                kocka.GetComponent<MeshRenderer>().material = crveni;
            }
            else
            {
                kocka.GetComponent<MeshRenderer>().material = plavi;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
