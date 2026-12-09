using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    SpriteRenderer sprite;

    public int enemyHealth = 22;
    public float speed = 2f;

    

    private bool invincible = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position += Vector3.left * speed * Time.deltaTime;
        Death();
        if (invincible)
        {
            sprite.color = new Color(1, 0.6f, 0.6f, 1);
        }
        else
        {
            sprite.color = new Color(0.8f, 0.2f, 0.2f, 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sword") && !invincible)
        {
            enemyHealth -= PlayerAttack.dmg;
            invincible = true;
            StartCoroutine(InvincibilityTimer());
        }
    }

    void Death()
    {
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
            PlayerXP.xp++;
        }
    }

    IEnumerator InvincibilityTimer()
    {
        
        yield return new WaitForSeconds(0.5f);
        invincible = false;
    }
}
