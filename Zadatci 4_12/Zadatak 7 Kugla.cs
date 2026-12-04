using UnityEngine;

public class Zadatak7Kugla : MonoBehaviour
{
    [SerializeField] private float snaga = 20f;
    [SerializeField] private float iznosSmanjenja = 0.2f;

    private void Start()
    {
        GetComponent<Rigidbody>().AddForce(transform.forward * snaga, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Meta"))
        {
            collision.gameObject.GetComponent<Zadatak7Meta>().Smanji(iznosSmanjenja);
            Destroy(this.gameObject);
        }
    }
}
