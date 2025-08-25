using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyGun : MonoBehaviour
{
    public GameObject enemyBullet;

    // Start is called before the first frame update
    void Start()
    {
        Invoke("fireBullet", 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void fireBullet()
    {
        GameObject player = GameObject.FindGameObjectWithTag("player");
        if (player != null) 
        {
            GameObject bullet = GameObject.Instantiate(enemyBullet);
            
            bullet.transform.position = transform.position;

            Vector2 direction = (player.transform.position - bullet.transform.position).normalized;
            bullet.GetComponent<enemyBullet>().Setdirection(direction);
        }
    }
}
