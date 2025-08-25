using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalEnemyController : MonoBehaviour
{

    public  float speed;
    public int hp;
    public int maxhealth =1;

    public GameObject ScoreText;

    public GameObject explosion;
    // Start is called before the first frame update
    void Start()
    {
        speed = 2f;
        hp = 1;
        ScoreText = GameObject.FindGameObjectWithTag("score");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 position = transform.position;

        position = new Vector2(position.x, position.y-speed*Time.deltaTime);
        transform.position = position;

        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        if(transform.position.y < min.y)
        {
            Destroy(gameObject);
        }
    }



    public void ModifyHealth(int health)
    {
        hp += health;
        if (hp > maxhealth) 
        {
            hp = maxhealth; 
        }
        if (hp <= 0)
        {
            Destroy(gameObject);
            ScoreText.GetComponent<ScoreCalculate>().Score += 10;
            playexplosion();

        }
    }



    void playexplosion()
    {
        GameObject explosions = GameObject.Instantiate(explosion);
        explosions.transform.position = transform.position;
    }

}
