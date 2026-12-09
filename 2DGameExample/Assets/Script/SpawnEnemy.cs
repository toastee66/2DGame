using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;

public class ThirtySecondTimer : MonoBehaviour
{
    public PlayerHealth health;
    public GameObject enemy;
    public GameObject healthPack;
    public GameObject spawnPoint;

    public PlayerXP playerXP;

    public bool reset = true;
    public bool spawnEnemies = true;

    private int coinFlip;

    private float posX;
    private float posY;
    private Vector3 pos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (reset)
        {
            StartCoroutine(SpawnEnemy());
            reset = false;
        }
            
    }

    IEnumerator SpawnEnemy()
    {
        pos = spawnPoint.transform.position;

        yield return new WaitForSeconds(5f);
        if (spawnEnemies)
        {
            posX = pos.x + Random.Range(-1f, 1f);
            posY = pos.y + Random.Range(-1f, 1f);
            pos = new Vector3(posX, posY);
            GameObject newEnemy = Instantiate(enemy, pos, Quaternion.identity);
            coinFlip = Random.Range(0, 2);
            if (coinFlip == 1)
            {
                pos = spawnPoint.transform.position;
                posX = Random.Range(-3f, -1f);
                posY = Random.Range(-1f, 1f);
                pos = pos - new Vector3(posX, posY);
                GameObject pack = Instantiate(healthPack, pos, Quaternion.identity);
            }
        }
        reset = true;
    }
}
