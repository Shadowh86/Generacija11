using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class IncreaseSize : MonoBehaviour
{
    float minSize = 1;
    float maxSize = 3;
    float duration = 2;

    float timer;
    bool hasStarted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            StartCoroutine(PovecajVelicinu());
            hasStarted = true;
        }
        if (hasStarted) timer += Time.deltaTime;
    }

    IEnumerator PovecajVelicinu()
    {
        float speed = (maxSize - minSize) / duration;
        float size = minSize;
        

        Debug.Log("Prvi while pocetak");
        while (size < maxSize)
        {
            size += speed * Time.deltaTime;
            transform.localScale = Vector3.one * size;
            Debug.Log($"{timer}");
            yield return null;
        }
        yield return new WaitForSeconds(1);

        while (size > minSize)
        {
            size -= speed * Time.deltaTime;
            transform.localScale = Vector3.one * size;
            yield return new WaitForEndOfFrame();
        }

        StartCoroutine(PovecajVelicinu());
    }
}
