using UnityEngine;
using UnityEngine.InputSystem;

public class SaveSystem : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //PlayerPrefs.SetFloat("djuro", 10.55f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.P].wasPressedThisFrame)
        {
            
            Debug.Log(PlayerPrefs.GetFloat("djuro"));
        }
    }
}
