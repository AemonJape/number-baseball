using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int SceneNum;
    
     [HideInInspector]
    public static int DigtNum = 4;
     [HideInInspector]
    public static int Mode = 1;//0=1P, 1=1PvsAI,2=PvP

    public void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("GameController");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        UnityEngine.SceneManagement.Scene scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();

        if (scene.name == "Scene1")
        {
            SceneNum = 1;
        }
        else
        {
            SceneNum = 2;
        }
    }
}
