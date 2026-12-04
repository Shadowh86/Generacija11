using UnityEngine;

// Napravi kocku koja se stalno okreće oko Y osi, a brzinu okretanja postavi kao [SerializedField]
// Private float pa je mijenjaj dok igra radi.

public class Zadatak2 : MonoBehaviour
{
    [SerializeField] private float brzina = 90f;

    void Update()
    {
        transform.Rotate(0f, brzina * Time.deltaTime, 0f);  
    }
}
