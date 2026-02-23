using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using System.IO;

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
        LoadHighScoreData();
        Debug.Log("What is high score now? It is " + highScore + "and alias is " + highScoreAlias);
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

    //Creating save files
    [System.Serializable]
    class SaveData
    {
        public int highScore;
        public string highScoreAlias;
    }

    public void SaveHighScoreData()
    {
        SaveData data = new SaveData();
        data.highScore = highScore;
        data.highScoreAlias = highScoreAlias;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadHighScoreData()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            highScore = data.highScore;
            highScoreAlias = data.highScoreAlias;
        }
    }

    private void OnApplicationQuit()
    {
        SaveHighScoreData();
        Debug.Log("Application has been exited. What is high score now? It is " + highScore + "and alias is " + highScoreAlias);
    }

}
