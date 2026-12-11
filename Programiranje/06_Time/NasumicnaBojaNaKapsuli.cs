using UnityEngine;

public class NasumicnaBojaNaKapsuli : MonoBehaviour
{
    [SerializeField] float counter = 3;
    float timer;
    [SerializeField] Color[] boje;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= counter)
        {
            GetComponent<MeshRenderer>().material.color = RandomColor();
            timer = 0;
        }
    }

    private Color RandomColor()
    {
        int randomNumber = Random.Range(0, boje.Length);
        return boje[randomNumber];
    }
}
