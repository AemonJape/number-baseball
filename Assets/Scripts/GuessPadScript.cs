using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuessPadScript : MonoBehaviour
{
    private Color[] Colors = new Color[] { new Color(0.8f, 0.8f, 0.8f), Color.yellow, new Color(0.5f, 0.5f, 0.5f, 0.5f),Color.white};
    public int State = 0;//0=Grey, 1=Yellow, -1=fade, 2=White
    
    void Awake()
    {
        GetComponent<Image>().color = Colors[0];
    }
    
    public void ChangeState(int i)
    {
        if (i == 1)
        {
            if(State == 1)
            {
                State = 0;
            }
            else
            {
                State = 1;
            }
        }
        else
        {
            if(State == -1)
            {
                State = 0;
            }
            else
            {
                State = -1;
            }
        }
        ColorButton();
    }

    public void ChangeMacroState(int i)
    {
        State = i;
        ColorButton();
    }

    private void ColorButton()
    {
        switch (State)
        {
            case 0:
                GetComponent<Image>().color = Colors[0];
                break;
            case 1:
                GetComponent<Image>().color = Colors[1];
                break;
            case 2:
                GetComponent<Image>().color = Colors[3];
                break;
            case -1:
                GetComponent<Image>().color = Colors[2];
                break;
            default:
                break;
        }
    }
}
