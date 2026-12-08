using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class OdgodjenoInstanciranje : MonoBehaviour
{
    [SerializeField] GameObject cubePrefab;
    [SerializeField] float delay = 1f;

    IEnumerator coroutine;

    void Start()
    {
        coroutine = CreateCube(delay);
        StartCoroutine(coroutine);
    }

    private void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            //StopAllCoroutines();
            StopCoroutine(coroutine);
        }
    }



    public IEnumerator CreateCube(float delay)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 pozicija = new Vector3(i * 1, 1, 0);
            GameObject tempPlocica = Instantiate(
                cubePrefab, pozicija, Quaternion.identity);
            tempPlocica.AddComponent<Rigidbody>();
            yield return new WaitForSeconds(delay);

        }
            Debug.Log("Finito");
    }
}