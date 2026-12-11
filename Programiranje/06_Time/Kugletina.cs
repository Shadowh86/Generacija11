using UnityEngine;

public class Kugletina : MonoBehaviour
{
    //Treba se smanjivati
    //Neka sila kretanja
    public bool hasReduced;
    Rigidbody rigidBody;
    [SerializeField] float speed = 1000;
    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rigidBody.AddForce(transform.forward * speed);
    }

    private void Update()
    {
        if(hasReduced)
        {
            transform.localScale -= Vector3.one * Time.deltaTime;
            if(transform.localScale.x <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

}
