using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuUIHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public TMP_InputField aliasText;
    public string playerAlias;

    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartNew()
    {
        //Update alias before loading scene and update the MainManagerStart
        playerAlias = aliasText.text;
        SceneManager.LoadScene(1);
        Debug.Log(playerAlias);
    }

}
