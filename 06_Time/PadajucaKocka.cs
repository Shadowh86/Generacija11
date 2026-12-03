using UnityEngine;

public class PadajucaKocka : MonoBehaviour
{
    Color zelenaBoja = Color.green;

    float timeDelay = 3f;
    [SerializeField] float timer;

    bool hasFallen;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            
            GetComponent<MeshRenderer>().material.color = zelenaBoja;
            hasFallen = true;
        }
    }

    private void Update()
    {
        if (hasFallen)
        {
            timer += Time.deltaTime;

            if (timer > timeDelay)
            {
                Destroy(gameObject);
            }
        }
        
    }

   
}
