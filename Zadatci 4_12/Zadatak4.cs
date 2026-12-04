using UnityEngine;

// Pomoću for petlje napravi 6 sfera s CreatePrimitive u redu po X i svakoj dodaj Rigidbody kroz kod
// (AddComponent<RigidBody>()), tako da sve padnu na pod

public class Zadatak4 : MonoBehaviour
{
    [SerializeField] private int broj = 6;
    [SerializeField] private float razmak = 1.5f;
    [SerializeField] private float visina = 5f;
    [SerializeField] private GameObject sferaPrefab;

    private void Start()
    {
        for(int i = 0; i < broj; i++)
        {
            GameObject sfera = Instantiate(sferaPrefab);
            sfera.transform.position = new Vector3(i + razmak, visina, 0);
        }
    }
}
