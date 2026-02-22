using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class MainManagerStart : MonoBehaviour
{
    public static MainManagerStart Instance;

    public TMP_InputField aliasText;
    public string playerAlias;
    //public MainManager MainManager;

    public int playerScore;
    public int highScore;
    public string highScoreAlias;

    //Create variable to store the alias entered by player

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        //Set highscore to 0 to start
        highScore = 0;
    }

    public void StartNewGame()
    {
        //Update alias before loading scene and update the MainManagerStart
        playerAlias = aliasText.text;
        SceneManager.LoadScene(1);
        Debug.Log(playerAlias);
    }

    public void DetermineHighScore()
    {
        if (playerScore > highScore)
        {
            highScore = playerScore;
            highScoreAlias = playerAlias;
        }

        //Debug.Log("playerScore is " + playerScore);
        //Debug.Log("highScore is " + highScore);
        //Debug.Log("highScoreAlias is " + highScoreAlias);

    }
    
}
