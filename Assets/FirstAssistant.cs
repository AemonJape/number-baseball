using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstAssistant : MonoBehaviour
{
    public GameObject DigtPanel;
    public GameObject ModePanel;
    private int Explanation = 0; // 0= off, 1= on
    public GameObject HowToPlay;
    public GameObject Select;
    public GameObject ExplPanel;

    private void Start()
    {
        Digit(GameManager.DigtNum);
        PlayerSelect(GameManager.Mode);
    }

    public void End()
    {
        Application.Quit();
    }

    public void Digit(int n)
    {
        if (n == 3)
        {
            GameManager.DigtNum = 3;
            DigtPanel.GetComponent<RectTransform>().localPosition = new Vector3(-120, 0, 0);
        }
        else if (n == 4)
        {
            GameManager.DigtNum = 4;
            DigtPanel.GetComponent<RectTransform>().localPosition = new Vector3(-120, -50, 0);
        }
    }

    public void PlayerSelect(int n)
    {
        if (0 <= n && n < 3)
        {
            GameManager.Mode = n;
            ModePanel.GetComponent<RectTransform>().localPosition = new Vector3(0, -50 * n);
        }
    }

    public void Play()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Scene2");
    }

    public void Expl()
    {
        if (Explanation == 0)
        {
            Explanation = 1;
            Select.SetActive(false);
            HowToPlay.GetComponent<RectTransform>().localPosition = new Vector3(240, 80, 0);
            ExplPanel.SetActive(true);
        }
        else
        {
            Explanation = 0;
            Select.SetActive(true);
            HowToPlay.GetComponent<RectTransform>().localPosition = new Vector3(120, -80, 0);
            ExplPanel.SetActive(false);
        }
    }
}
