using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float playerJumpForce = 20f;
    public float playerSpeed = 5f;
    public GameObject bulletPrefab;
    public Sprite[] mySprites;
    private int index = 0;
    private GameManager myGameManager;
    private Rigidbody2D myrigidbody2D;
    private SpriteRenderer mySpriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(WalkCoRutine());
        myGameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x, playerJumpForce);
        }
        myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);
        if (Input.GetKeyDown(KeyCode.E))
        {
            GameObject prefabToInstantiate = bulletPrefab;
            if (prefabToInstantiate == null)
            {
                GameObject found = GameObject.Find("Bullet");
                if (found != null) prefabToInstantiate = found;
            }

            if (prefabToInstantiate != null)
            {
                Instantiate(prefabToInstantiate, transform.position, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning("PlayerController: 'bulletPrefab' no está asignado y no se encontró 'Bullet' en la escena.");
            }
        }
    }

    IEnumerator WalkCoRutine()
    {
        yield return new WaitForSeconds(0.05f);
        mySpriteRenderer.sprite = mySprites[index];
        index++;
        if (index == 8)
        {
            index = 0;
        }
        StartCoroutine(WalkCoRutine());
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ItemGood"))
        {
            Destroy(collision.gameObject);
            myGameManager.AddScore();
        }
        else if (collision.CompareTag("ItemBad"))
        {
            Destroy(collision.gameObject);
            PlayerDeath();
        }
        else if (collision.CompareTag("DeathZone"))
        {
            Destroy(collision.gameObject);
            PlayerDeath();
        }
    }

    void PlayerDeath()
    {
        // Reload the currently active scene so this works independently of the scene name
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
