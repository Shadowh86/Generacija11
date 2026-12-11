using UnityEngine;

public class Meta : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        collision.gameObject.GetComponent<Kugletina>().hasReduced = true;
    }
}
