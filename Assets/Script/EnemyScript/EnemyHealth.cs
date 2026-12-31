using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float health; 
    public Image healthUI; 
    float maxHealth; 
    void Start()
    {
        maxHealth = health; 
    }
    public void TakeDamage(float damage)
    {
        health -= damage; 
        healthUI.fillAmount = health/maxHealth; 
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
