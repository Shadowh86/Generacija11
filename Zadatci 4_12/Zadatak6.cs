using UnityEngine;

// Napravi spawner koji svakih 1.5 sekundi instancira kocku na nasumičnoj poziciji iznad poda.
// Kada kocka padne na pod, dobije Crveni materijal i pusti zvuk udarca

public class Zadatak6 : MonoBehaviour
{
    [SerializeField] private GameObject kockaPrefab;
    [SerializeField] private float razmak = 1.5f;
    [SerializeField] private float visina = 10f;
    [SerializeField] private float podrucje = 4f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= razmak)
        {
            Vector3 pozicija = new Vector3(Random.Range(-podrucje, podrucje), visina, Random.Range(-podrucje, podrucje));

            Instantiate(kockaPrefab, pozicija, Quaternion.identity);
            timer = 0;
        }
    }
}
