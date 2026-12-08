using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Image healthBar;
    [SerializeField] float maxHealth = 100;
    float currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        healthBar.fillAmount = currentHealth / maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.D].wasPressedThisFrame)
        {
            Health(Random.Range(-50, -1));
        }
        
        if (Keyboard.current[Key.H].wasPressedThisFrame)
        {
            Health(Random.Range(1, 20));
        }


    }

    private void Health(float amount)
    {
        
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        if(currentHealth <= 0)
        {
            currentHealth = 0;

        }
        healthBar.fillAmount = currentHealth / maxHealth;
    }
}
