using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HealthSedondDecrease : MonoBehaviour
{
    [SerializeField] Image healthBar;
    [SerializeField] float maxHealth = 100;

    float currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        healthBar.fillAmount = currentHealth / maxHealth;
        InvokeRepeating(nameof(DecreaseHealth), 0, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.H].wasPressedThisFrame)
        {
            float healAmount = maxHealth * 0.2f;
            currentHealth += healAmount;
            healthBar.fillAmount = currentHealth / maxHealth;

        }
    }

    void DecreaseHealth()
    {
        currentHealth--;
        healthBar.fillAmount = currentHealth / maxHealth;
        if (currentHealth < 0)
        {
            CancelInvoke(nameof(DecreaseHealth));
        }
    }
}
