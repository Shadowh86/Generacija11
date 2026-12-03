using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject prefabKocke;
    [SerializeField] float timeDelay = 1f;
    [SerializeField] float spawnLife = 10f;

    float timer;
    float spawnTimer;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        spawnTimer += Time.deltaTime;
        if(timer >= timeDelay )
        {
            Instantiate(prefabKocke, Randomposition(), Quaternion.identity);
            timer = 0f;
        }

        if( spawnTimer >= spawnLife)
        {
            gameObject.SetActive(false);
        }
    }

    Vector3 Randomposition()
    {
        //x -1 do 16
        // z -9 do 9
        Vector3 randomPosition = new Vector3(Random.Range(-1f, 16f), transform.position.y, Random.Range(-9f, 9f));
        return randomPosition;
    }
}
