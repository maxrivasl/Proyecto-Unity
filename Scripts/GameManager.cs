using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
 
public class GameManager : MonoBehaviour
{
    private int score = 0;
    public Text textScore;
    public event Action<int> OnScoreChanged;

    public void AddScore()
    {
        score++;
        UpdateScoreText();
        OnScoreChanged?.Invoke(score);
    }

    private void UpdateScoreText()
    {
        if (textScore != null)
        {
            textScore.text = score.ToString();
        }
        else
        {
            Debug.LogWarning("GameManager: textScore no está asignado en el inspector.");
        }
    }

    void Start()
    {
        UpdateScoreText();
        OnScoreChanged?.Invoke(score);
    }
}
