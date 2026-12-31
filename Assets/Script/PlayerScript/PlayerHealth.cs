using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{

    // health Player
    public int health; 
    public GameObject[] healthUI; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void TakeDamage()
    {
        health--;
        if (health <= 0)
        {
            health = 0 ; 
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        healthUI[health].SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            TakeDamage();
        }else if (collision.CompareTag("Spike"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
