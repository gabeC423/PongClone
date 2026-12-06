using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class ScoreScript : MonoBehaviour
{
    public TMP_Text rightSore;
    public TMP_Text leftScore;
    int scoreL = 0;
    int scoreR = 0;
    public static String winner = "X";
    public TMP_Text winnerText;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (scoreR > scoreL)
        {
            winner = "Right";
        }
        else if (scoreL > scoreR)
        {
            winner = "Left";
        }

        Debug.Log(winner);

        winnerText.text = winner + " Player Wins!";

    }

    public void updateLeftScore()
    {
        scoreL += 1;
        leftScore.text = scoreL.ToString();
    }

    public void updateRightScore()
    {
        scoreR += 1;
        rightSore.text = scoreR.ToString();
    }

    public int GetHighestScore()
    {
        return Mathf.Max(scoreL, scoreR);
    }

    public void ResetScores()
    {
        scoreR = 0;
        scoreL = 0;
    }

}
