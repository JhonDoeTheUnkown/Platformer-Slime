using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    // bullets
    public GameObject bullets; 
    public Transform shotpoint; 

    // Update is called once per frame
    void Update()
    {
        Shoot();
    }
    void Shoot()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Instantiate(bullets,shotpoint.position,transform.rotation);
        }
    }
}
