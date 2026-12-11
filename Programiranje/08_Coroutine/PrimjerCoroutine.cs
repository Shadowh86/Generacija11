using System.Collections;
using UnityEngine;

public class PrimjerCoroutine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {

        Debug.Log("Cekam 3 sekunde");
        yield return new WaitForSeconds(3f);
        StartCoroutine(Nekako());
    }


    IEnumerator Nekako()
    {
        Debug.Log("Cekam 2 sekunde");
        yield return new WaitForSeconds(2f);
        Debug.Log("Prosle su 2 sekunde");
        yield return new WaitForSeconds(2f);
        Debug.Log("Prosle su 2 sekunde");
        

    }
}
