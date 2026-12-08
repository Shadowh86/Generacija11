using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoroutineTop : MonoBehaviour
{
    [SerializeField] Kugletina kuglaPrefab;
    [SerializeField] Transform muzzle;

    bool isFireing;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame && !isFireing)
        {
            StartCoroutine(Pucanje());
        }
    }

    IEnumerator Pucanje()
    {
        isFireing = true;

        for (int i = 0; i < 3; i++)
        {
            Instantiate(kuglaPrefab, muzzle.position, Quaternion.identity);
            yield return new WaitForSeconds(0.2f);
        }

        isFireing= false;
    }
}
