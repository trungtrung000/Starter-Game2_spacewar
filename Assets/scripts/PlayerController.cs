using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public GameObject GM;///reference game manager


    const int maxhp= 3;

    public float speed = 4f;
    public int hp;
    public Text LivesUIText;
    float iframeTime; //ivincible time

    public GameObject playerbullet;
    public GameObject bulletposition1;
    public GameObject bulletposition2;
    public GameObject explosion;

    public void Init()
    {
        hp = maxhp;
        LivesUIText.text = hp.ToString();
        transform.position = new Vector2(180, 152);
        gameObject.SetActive(true);
    }
    
    
    // Start is called before the first frame update
    void Start()
    {
        Init();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            shoot();
        }
        iframeTime += Time.deltaTime;



        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 direction = new Vector2(x, y).normalized;

        move(direction);
    }

    public void move(Vector2 direction)
    {
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0,0));
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1,1));

        max.x =max.x - 0.225f;
        min.x = min.x + 0.225f;

        max.y = max.y - 0.285f;
        min.y = min.y + 0.285f;

        Vector2 pos = transform.position;

        pos += direction * speed * Time.deltaTime;

        pos.x = Mathf.Clamp(pos.x,min.x,max.x);
        pos.y = Mathf.Clamp(pos.y,min.y,max.y);

        transform.position = pos;
    }

    public void shoot()
    {

        GameObject bullet01 = GameObject.Instantiate(playerbullet);
        bullet01.transform.position = bulletposition1.transform.position;

        GameObject bullet02 = GameObject.Instantiate(playerbullet);
        bullet02.transform.position = bulletposition2.transform.position;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (((collision.tag == "enemy") || (collision.tag == "enemybullet")) && iframeTime>=1.6f)
        {
            hp--;
            LivesUIText.text = hp.ToString();
            iframeTime = 0;
            //nhap nhay nhan vat sau khi mat mau
            StartCoroutine(FlashRoutine());
            if (hp <=0)
            {
                playexplosion();
                gameObject.SetActive(false);
                GM.GetComponent<GameManager>().SetGameManagerState(GameManager.GameManagerState.GameOver);
            }
            
        }
    }

    void playexplosion()
    {
        GameObject explosions = GameObject.Instantiate(explosion);
        explosions.transform.position = transform.position;
    }

    public SpriteRenderer spriteRenderer;      // Sprite Renderer của nhân vật
    public float flashTime = 0.1f;             // Thời gian nhấp nháy mỗi lần
    public int flashRepeat = 8;
    IEnumerator FlashRoutine()
    {
        for (int i = 0; i < flashRepeat; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(flashTime);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(flashTime);
        }
    }


}
