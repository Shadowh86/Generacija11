using UnityEngine;

public class Zadatak4_6 : MonoBehaviour
{
    public Color[] boje;

    private void OnCollisionEnter(Collision collision)
    {
        GetComponent<MeshRenderer>().material.color = RandomColor();
    }

    private Color RandomColor()
    {
        int randomNumber = Random.Range(0, boje.Length);
        return boje[randomNumber];
    }
}
