using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeColour : MonoBehaviour
{
    public Material djuro;
    public Color[] boje;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // material = GetComponent<MeshRenderer>().material;
        djuro.color = RandomColor();
        
    }

    private Color RandomColor()
    {
        int randomNumber = Random.Range(0, boje.Length);
        return boje[randomNumber];
    }

    private void Update()
    {
        if (Keyboard.current[Key.R].wasPressedThisFrame)
        {
            djuro.color = RandomColor();
        }
    }
}
