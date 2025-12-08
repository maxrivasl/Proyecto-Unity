using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float bulletSpeed = 10f;
    private Rigidbody2D myRigidbody2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody2D = GetComponent<Rigidbody2D>();
        if (myRigidbody2D != null)
        {
            myRigidbody2D.linearVelocity = new Vector2(bulletSpeed, 0f);
        }
        else
        {
            Debug.LogWarning("BulletController: no hay Rigidbody2D en la bala.");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("BulletController: OnTriggerEnter2D llamado con: " + collision.gameObject.name + " (tag: " + collision.tag + ")");
        
        if (collision.CompareTag("ItemBad") || collision.CompareTag("Enemy"))
        {
            Debug.Log("BulletController: Destruyendo " + collision.gameObject.name);
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
