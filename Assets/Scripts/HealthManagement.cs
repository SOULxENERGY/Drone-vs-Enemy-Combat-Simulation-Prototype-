using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HealthManagement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Image healthBarImage;
    public float maxHealth = 100;
   private float currentHealth;
   
    void Start()
    {
        currentHealth = maxHealth;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (healthBarImage)
        {
            healthBarImage.fillAmount = currentHealth / maxHealth;
        }
        
        
    }

    public void Heal(float healing)
    {
        currentHealth += healing;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

    }


    public bool Damage(float damagePower)
    {
  
      
        currentHealth -= damagePower;
        if (currentHealth < 0)
        {
            currentHealth = 0;
            this.gameObject.SetActive(false);
        }

        return true;
    }
    

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

}
