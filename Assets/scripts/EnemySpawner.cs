using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject normalEnemy01;
    float maxSpawnRateInSeconds = 5f;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnEnemy()
    {
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));

        GameObject anEnemy = GameObject.Instantiate(normalEnemy01);
        anEnemy.transform.position = new Vector2(Random.Range(min.x, max.x), max.y);

        NextSpawn();
    }

    void NextSpawn()
    {
        float SpawnInSecond;
        if (maxSpawnRateInSeconds > 1f)
        {
            SpawnInSecond = Random.Range(1f, maxSpawnRateInSeconds);
        }
        else
        {
            SpawnInSecond = 1f;
        }
        Invoke("SpawnEnemy", SpawnInSecond);
    }

    void IncSpawnRate()
    {
        if (maxSpawnRateInSeconds > 1f) 
        {
            maxSpawnRateInSeconds--;
        }
        if (maxSpawnRateInSeconds == 1f)
        {
            CancelInvoke("IncSpawnRate");
        }
    }

    public void LetEnemySpawn()
    {
        Invoke("SpawnEnemy", maxSpawnRateInSeconds);

        InvokeRepeating("IncSpawnRate", 1f, 2f);
    }

    public void UnSpawnEnemy()
    {
        CancelInvoke("SpawnEnemy");
        CancelInvoke("IncSpawnRate");
    }
}
