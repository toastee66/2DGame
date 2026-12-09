using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;
    public Rigidbody2D rb;

    public SpriteRenderer spriteRenderer;

    public Sprite girltop;
    public Sprite girldown;
    public Sprite girlleft;
    public Sprite girlright;

    public GameObject Weapon;
    public GameObject Spawner;
    public ThirtySecondTimer spawnScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Movement();

        
}

    void Movement()
    {

        // Horizontal Movement
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            spriteRenderer.sprite = girlleft;
            Weapon.transform.localScale = new Vector3(-1.47f, 1.47f, 1.47f);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
            spriteRenderer.sprite = girlright;
            Weapon.transform.localScale = new Vector3(1.47f, 1.47f, 1.47f);
        }
        else
        {
            speedX = 0;
        }

        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;
            spriteRenderer.sprite = girltop;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            spriteRenderer.sprite = girldown;
        }
        else
        {
            speedY = 0;
        }

        // speed boost
        if (Keyboard.current.mKey.isPressed)
        {
            speedX *= 1.8f;
            speedY *= 1.8f;
        }

        rb.linearVelocity = new Vector2(speedX, speedY);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SafeZone"))
        {
            spawnScript.spawnEnemies = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("SafeZone"))
        {
            spawnScript.spawnEnemies = true;
        }
    }
}
