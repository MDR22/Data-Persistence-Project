using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class MainManagerStart : MonoBehaviour
{
    public static MainManagerStart Instance;

    public string playerAlias;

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
    }
    
}
