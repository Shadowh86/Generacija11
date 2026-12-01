using UnityEngine;

public class PrimjeriMetoda : MonoBehaviour
{
    private float currentHealth;
    private float maxHealth = 100;

    private bool isDead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log(currentHealth.ToString());

        TakeDamage(27);

        Debug.Log(currentHealth.ToString());
    }

    void NekakoNazvanaMetoda()
    {

    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            isDead = true;
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        
        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

    }


}
