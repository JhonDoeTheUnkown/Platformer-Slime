using UnityEngine;

public class EnemyController : MonoBehaviour
{

    // Movment speed
    public float movementSpeed; 
    public bool isFacingRight; 

    // checker
    public Transform groundChecker; 
    public float groundRadius; 
    public LayerMask whatIsGround; 

    public Transform healthBarHUD; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right*movementSpeed*Time.deltaTime); 
        if (!ThereIsGround())
        {
            if (isFacingRight)
            {
                healthBarHUD.localEulerAngles = Vector2.up *180;
                
                transform.eulerAngles = Vector2.up * 180; 
                isFacingRight = false; 
            }else
            {
               healthBarHUD.localEulerAngles = Vector2.zero;
                transform.eulerAngles = Vector2.zero; 
                isFacingRight = true; 
            }
        }
    }

    bool ThereIsGround()
    {
        return Physics2D.OverlapCircle(groundChecker.position, groundRadius, whatIsGround); 
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundChecker.position, groundRadius);
    }
}
