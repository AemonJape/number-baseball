using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyInputScript : MonoBehaviour
{
    public int[] ButtonNumber;

    private KeyCode[] ButtonCode = new KeyCode[] {KeyCode.Alpha0, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4,
            KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9,
            KeyCode.Keypad0, KeyCode.Keypad1, KeyCode.Keypad2, KeyCode.Keypad3, KeyCode.Keypad4,
            KeyCode.Keypad5, KeyCode.Keypad6, KeyCode.Keypad7, KeyCode.Keypad8, KeyCode.Keypad9,
            KeyCode.Backspace, KeyCode.Return, KeyCode.KeypadEnter};

    private void Start()
    {
        KeyCode[] k = new KeyCode[ButtonNumber.Length];
        for (int i = 0; i < ButtonNumber.Length; i++)
        {
            k[i]=ButtonCode[ButtonNumber[i]];
        }
        ButtonCode = k;
    }

    private void Update()
    {
        for(int i =0; i < ButtonCode.Length; i++)
        {
            if (Input.GetKeyDown(ButtonCode[i]))
            {
                GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            }
        }
    }
}
