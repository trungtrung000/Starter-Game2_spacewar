using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyBullet : MonoBehaviour
{
    float speed;    // Start is called before the first frame update
    Vector2 _direction;
    bool isready;


    private void Awake()
    {
        speed = 5f;
        isready = false;
    }
    void Start()
    {
        
    }



    //setup bullet
    public void Setdirection(Vector2 direction)
    {
        _direction = direction.normalized;
        isready = true;
    }
    // Update is called once per frame
    void Update()
    {
        if (isready) 
        {
            Vector2 position = transform.position;

            position += _direction * speed * Time.deltaTime;
            transform.position = position;

            Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
            Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1,1));
            if ((transform.position.y < min.y) || (transform.position.y > max.y) || (transform.position.x < min.x) || (transform.position.x > max.x))
            {
                Destroy(gameObject);
            }
        }
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "player")
        {
            Destroy(gameObject) ;
        }
    }
}
