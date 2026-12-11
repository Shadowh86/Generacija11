using UnityEngine;

public class SkriptaSMetodom : MonoBehaviour
{
    //Zelim da se promjeni velicina
    public void MjenjanjeVelicine(Vector3 objectScale, GameObject ovajObjekt)
    {
        transform.localScale -= objectScale;
    }
}
