using UnityEngine;

public class Zadatak5_1 : MonoBehaviour
{
    [SerializeField] private Vector3 povecavanje;
    [SerializeField] Color boja;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<MjenjanjeBojeIScale>().
                 ChangeScaleAndColor(boja, povecavanje);
        }
    }
}
