using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemplateTest : MonoBehaviour
{
    public FeedbackProfile feedback;
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameFeel.Play(feedback);
            ScoreManager.Instance.AddScore(10);
            ScoreManager.Instance.IncreaseMultiplier(1);
            AudioManagerCS.instance.Play("test");
            Invoke("ResetScoreMultiplier", .25f);
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            GameManager.instance.GAMEOVER();
        }
    }

    void ResetScoreMultiplier()
    {
        ScoreManager.Instance.ResetMultiplier();
    }

    void ResetScore()
    {
        ScoreManager.Instance.ResetScore();
    }

}
