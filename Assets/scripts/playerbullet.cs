using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerbullet : MonoBehaviour
{
    float speed;
    int damage;

    // Start is called before the first frame update
    void Start()
    {
        speed = 8f;
        damage = 2;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 position = transform.position;

        position = new Vector2(position.x, position.y + speed*Time.deltaTime);

        transform.position = position;

        Vector2 max = Camera.main.ViewportToWorldPoint ( new Vector2(1,1));

        if (transform.position.y > max.y)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemy")
        {
            NormalEnemyController enemy = collision.GetComponent<NormalEnemyController>();
            if (enemy != null)
            {
                enemy.ModifyHealth(-damage);
            }
            else
            {
                collision.GetComponent<NormalEnemyController>().ModifyHealth(-damage);
            }
            Destroy(gameObject);
        }
    }


   
}
