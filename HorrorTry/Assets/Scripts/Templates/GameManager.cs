using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;


    [Header("UI")]
    public GameObject gameoverPanel;
    public CanvasGroup fadeCanvas;

    [Header("GamePlay")]
    public Entity player;
    public bool isGameOver;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        fadeCanvas.alpha = 1.0f;
        fadeCanvas.DOFade(0.0f, 2.0f);
    }
    
    public void STARTGAME()
    {

    }

    public void GAMEOVER()
    {
        isGameOver = true;
        StartCoroutine(Enum_Gameover());
    }

   
    IEnumerator Enum_Gameover()
    {
        yield return Leaderboard.instance.SubmitScoreRoutine(ScoreManager.Instance.GetCurrentScore());
        yield return new WaitForSeconds(1.5f);

        yield return Leaderboard.instance.FetechLeaderboardRoutine();
        yield return Leaderboard.instance.FetechPersonalScoreRoutine();
       
        gameoverPanel.SetActive(true);
    }


}
