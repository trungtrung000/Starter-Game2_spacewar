using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject playButton;
    public GameObject player;
    public GameObject EnemySpawn;
    public GameObject GameOver;
    public GameObject LivesUI;
    public GameObject ScoreUI;
    public GameObject ScoreUIText;

    public enum GameManagerState
    {
        Opening,
        Gameplay,
        GameOver,
    }

    GameManagerState GMState;

    void Start()
    {
        GMState = GameManagerState.Opening;
    }
    

    void UpdateGameManagerState()
    {
        switch(GMState) 
        {
            case GameManagerState.Opening:
                ///hide game over
                GameOver.SetActive(false);
                ///set gameplay button visible
                playButton.SetActive(true);

                LivesUI.SetActive(false);
                ScoreUI.SetActive(false);
                ScoreUIText.GetComponent<ScoreCalculate>().Score = 0;
                break;
            case GameManagerState.Gameplay:
                playButton.SetActive(false);
                ScoreUI.SetActive(true);
                LivesUI.SetActive(true);

                player.GetComponent<PlayerController>().Init();

                EnemySpawn.GetComponent<EnemySpawner>().LetEnemySpawn();
                break;
            case GameManagerState.GameOver:
                ///stop enemy spawn
                EnemySpawn.GetComponent <EnemySpawner>().UnSpawnEnemy();
                ///display game over
                GameOver.SetActive(true);
                ///chang back to opening state
                Invoke("ChangetoOpeningState", 4f);
                break;
        
        
        
        
        }
    }

    public void SetGameManagerState(GameManagerState state)
    {
        GMState=state;
        UpdateGameManagerState();
    }


    public void StartGamePLay()
    {
        GMState = GameManagerState.Gameplay;
        UpdateGameManagerState();
    }

    public void ChangetoOpeningState()
    {
        SetGameManagerState(GameManagerState.Opening);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
