using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] GameObject coinPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RandomSpawn();  
    }

    void RandomSpawn()
    {
        for (int i = 1; i <= 5; i++)
        {
            Vector3 randomPosition =
                new Vector3(Random.Range(-2, 16), 1, Random.Range(-9, 9));

            GameObject coin = 
                Instantiate(coinPrefab, randomPosition, Quaternion.identity);
          
        }
    }
}
