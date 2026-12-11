using UnityEngine;

public class SkriptaKojaZove : MonoBehaviour
{
    [SerializeField] Vector3 pero = new Vector3(0.2f, 0.2f, 0.2f);

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //Na drugom objektu promjeniti velicinu
            other.GetComponent<SkriptaSMetodom>().MjenjanjeVelicine(pero, other.gameObject);

            if(other.transform.localScale.x < 0.1f)
            {
                Destroy(other.gameObject);
            }

        }
    }
}
