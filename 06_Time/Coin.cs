using UnityEngine;

public class Coin : MonoBehaviour
{
  

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, Random.Range(20, 180) * Time.deltaTime, 0);
    }
}
