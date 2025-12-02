using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float playerJumpForce = 20f;
    public float playerSpeed = 5f;
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public Sprite[] mySprites;
    private int index = 0;

    private Rigidbody2D myrigidbody2D;
    private SpriteRenderer mySpriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(WalkCoRutine());
        //myGameManager = FindObjectOfType<GameManager>();
    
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
                GameObject b = Instantiate(prefabToInstantiate, transform.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(bulletSpeed, 0f);
                }
                else
                {
                    Debug.LogWarning("PlayerController: la bala instanciada no tiene Rigidbody2D.");
                }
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
}
