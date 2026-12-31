using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    // fisik
    public float speed, damage, destroyTime; 

    void Awake()
    {
        Destroy(gameObject,destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right*speed*Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.transform.parent.GetComponent<EnemyHealth>().TakeDamage(damage);
            print("Terkena damage Enemy");
            Destroy(gameObject);
        }else if (collision.CompareTag("environment"))
        {
            Destroy(gameObject);
        }
    }

}
