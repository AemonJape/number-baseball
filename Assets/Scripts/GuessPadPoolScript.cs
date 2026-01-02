using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuessPadPoolScript : MonoBehaviour
{
    private GuessPadScript[] LowerScripts;

    private void Start()
    {
        LowerScripts = GetComponentsInChildren<GuessPadScript>();
    }

    public void ChangeState(int i)//1 up, 0 down
    {
        LowerScripts = GetComponentsInChildren<GuessPadScript>();
        int f = 0;
        if (i == 0)
        {
            f = 1;
            for (int n = 0; n < LowerScripts.Length; n++)
            {
                if (LowerScripts[n].State != -1 && f == 1)
                {
                    f = 0;
                }
            }
        }
        else
        {
            if (i == 1)
            {

            }
        }
        
        for (int n = 0; n < LowerScripts.Length; n++)
        {
            LowerScripts[n].ChangeMacroState(i);
        }
    }
}
