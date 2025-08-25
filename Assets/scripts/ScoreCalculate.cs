using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ScoreCalculate : MonoBehaviour
{
    Text ScoreText;
    int score;
    // Start is called before the first frame update

    public int Score
    {
        get 
        {
            return this.score;
        }
        set
        {
            this.score = value;
            updateScoreText();
        }
    }

    void Start()
    {
        ScoreText = GetComponent<Text>();
    }

    void updateScoreText()
    {
        string scoreStr = string.Format("{0:00000000}", score);
        ScoreText.text = scoreStr;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
