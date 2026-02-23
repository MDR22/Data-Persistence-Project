using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI GameOverText;
    public TextMeshProUGUI BestScoreText;

    public GameObject ScoreGO;
    public GameObject GameOverGO;
    public GameObject BestScoreGO;
    
    private bool m_Started = false;
    private int m_Points;
    
    private bool m_GameOver = false;

    //private int playerScore;
    //private int highScore;
    //private string highScoreAlias;

    
    // Start is called before the first frame update
    void Start()
    {
        //At the start, only show the player score
        ScoreGO.gameObject.SetActive(true);
        GameOverGO.gameObject.SetActive(false);
        BestScoreGO.gameObject.SetActive(false);

        //Set player alias in the score text
        ScoreText.text = $"{MainManagerStart.Instance.playerAlias} : 0";

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        
        int[] pointCountArray = new [] {1,1,2,2,5,5};
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"{MainManagerStart.Instance.playerAlias} : {m_Points}";
    }

    public void GameOver()
    {
        m_GameOver = true;

        //Determine if high score achieved
        MainManagerStart.Instance.playerScore = m_Points;

        MainManagerStart.Instance.DetermineHighScore();

        //Display the high score alias and score
        BestScoreText.text = $"Best Score\n{MainManagerStart.Instance.highScoreAlias}: {MainManagerStart.Instance.highScore}";

        BestScoreGO.gameObject.SetActive(true);
        GameOverGO.gameObject.SetActive(true);


    }

    private void OnApplicationQuit()
    {
        MainManagerStart.Instance.SaveHighScoreData();
        Debug.Log("Application has been exited. What is high score now? It is " + MainManagerStart.Instance.highScore + "and alias is " + MainManagerStart.Instance.highScoreAlias);
    }
}
