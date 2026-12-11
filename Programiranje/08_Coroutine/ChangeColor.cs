using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeColor : MonoBehaviour
{
   

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            StartCoroutine(CubeChangeColor());
        }
    }

    IEnumerator CubeChangeColor()
    {
        GetComponent<MeshRenderer>().material.color = Color.red;
        yield return new WaitForSeconds(1);
        GetComponent<MeshRenderer>().material.color = Color.green;
        yield return new WaitForSeconds(1);
        GetComponent<MeshRenderer>().material.color = Color.white;
    }
}
