using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnerInvoke : MonoBehaviour
{
    [SerializeField] GameObject cubePrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(CreateCube), 1, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            CancelInvoke(nameof(CreateCube));
        }
    }

    void CreateCube()
    {
        Vector3 pozicija = new Vector3(Random.Range(-4, 4), 10, Random.Range(-4, 4));
        Instantiate(cubePrefab, pozicija, Quaternion.identity);
    }
}
