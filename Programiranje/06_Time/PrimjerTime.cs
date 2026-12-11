using UnityEngine;
using UnityEngine.InputSystem;

public class PrimjerTime : MonoBehaviour
{
    [SerializeField] GameObject prefabKocke;
    [SerializeField] float timer;
    [SerializeField] float timeDuration = 2f;
    [SerializeField] float time;
    int counter;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= timeDuration)
        {
            Instantiate(prefabKocke, new Vector3(counter, counter,counter), Quaternion.identity);
            counter++;
            timer = 0;
            
        }

        if (Keyboard.current[Key.D].wasPressedThisFrame)
        {
            Time.timeScale += 1;
        }
        
        if (Keyboard.current[Key.A].wasPressedThisFrame)
        {
            Time.timeScale -= 1;
        }
    }
}
