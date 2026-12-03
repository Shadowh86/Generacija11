using UnityEngine;
using UnityEngine.InputSystem;

public class Topchina : MonoBehaviour
{
    [SerializeField] private GameObject kugletinaPrefab;
    [SerializeField] float timer;
    [SerializeField] float timeInterval = 2f;

    bool hasGamePaused;
    
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= timeInterval)
        {
            Instantiate(kugletinaPrefab, transform.position, Quaternion.identity);
            timer = 0;
        }

        if (Keyboard.current[Key.P].wasPressedThisFrame)
        {
            hasGamePaused = !hasGamePaused;

            if (hasGamePaused)
            {
                Time.timeScale = 0;

            }
            else
            {
                Time.timeScale = 1;
            }
        }
    }
}
