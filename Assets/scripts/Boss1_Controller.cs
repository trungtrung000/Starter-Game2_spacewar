
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class Boss1_Controller : NormalEnemyController
{
    new int maxhealth = 120;

    // Start is called before the first frame update
    void Start()
    {
        speed = 1f;
        hp = 120;
        ScoreText = GameObject.FindGameObjectWithTag("score");
    }

    // Update is called once per frame
    void Update()
    {
    }

    void Awake()
    {
        StartCoroutine(RandomMovementLoop());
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
            ScoreText.GetComponent<ScoreCalculate>().Score += 100;
            playexplosion();

        }
    }


    IEnumerator RandomMovementLoop()
    {
        while (true)
        {
            yield return StartCoroutine(move());
            yield return new WaitForSeconds(0.5f); // wait before next move
        }
    }
    void playexplosion()
    {
        GameObject explosions = GameObject.Instantiate(explosion);
        explosions.transform.position = transform.position;
    }
    IEnumerator move()
    {
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));

        max.x = max.x - 0.225f;
        min.x = min.x + 0.225f;

        max.y = max.y - 0.285f;
        min.y = min.y + 0.285f;


        while (true)
        {
           
            Vector2 targetPos = new Vector2(
                Random.Range(transform.position.x - 1, transform.position.x+1),
                Random.Range(transform.position.y - 1, transform.position.y+1)
            );
            while (targetPos.x>=max.x || targetPos.x<= (min.x+ (max.x - min.x) / 2) || targetPos.y>=max.y || targetPos.y<=min.y)
            {
                targetPos = new Vector2(
                Random.Range(transform.position.x - 1, transform.position.x + 1),
                Random.Range(transform.position.y - 1, transform.position.y + 1)
            );
            }
            // Move toward the target
            while ((Vector2)transform.position != targetPos)
            {
                transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
                yield return null;
            }

            // Wait before picking a new position
            yield return new WaitForSeconds(0.5f);
        }
    }
}
