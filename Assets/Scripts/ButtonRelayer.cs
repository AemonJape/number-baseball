using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonRelayer : MonoBehaviour
{
    public int DigtNum;
    [HideInInspector]
    public int Mode;//0=1P, 1=1PvsAI,2=PvP, 3=PlayerNumDecide(AI), 4=Player1Decide, 5=Player2Decide

    public Button[] NumberKeys;
    public GameObject[] Object4s;

    private int[] MysteryNum;
    private int[] PlayerNum = new int[0]; //store playernum when playing 1PvsAI
    private int[] Guess = new int[0];

    public Text GuessText;
    public Text MatchText;
    public Text InfoText;
    private string[] Info = new string[] {"Take A Guess!","Choose your number that the AI will try to match.","AI`s turn","You Won!","You Lost."};

    private string[] MatchHistory = new string[] { null };
    public Text[] MatchHistoryText;

    public int turn = 0;

    private void Start()
    {
        DigtNum = GameManager.DigtNum;
        Mode = GameManager.Mode;

        if (DigtNum == 4)
        {
            for (int i = 0; i < Object4s.Length; i++)
            {
                Object4s[i].SetActive(true);
            }
        }
        else
        {
            for (int i = 0; i < Object4s.Length; i++)
            {
                Object4s[i].SetActive(false);
            }
        }

        MysteryNum = RandomNumberGenerator();
        Guess = new int[0];
        if (Mode == 0)
        {
            MatchHistory = new string[] { null };
            MatchHistoryText[1].gameObject.SetActive(false);
        }
        else
        {
            MatchHistory = new string[] { null,null };
            MatchHistoryText[1].gameObject.SetActive(true);
        }
        GuessText.text = StringGenerator(Guess);
        for(int i = 0; i < MatchHistory.Length; i++)
        {
            MatchHistoryText[i].text = MatchHistory[i];
        }
        MatchText.text = null;

        if(Mode == 1)
        {
            StartCoroutine(PlayerNumDecider());
        }
        else
        {
            InfoText.text = Info[0];
        }
    }

    public void ButtonRelay(int n)
    {
        if (Mode != 1 || turn != 1)
        {
            Number(n);
        }
    }

    private IEnumerator NextGuess(string N)
    {
        if (MatchHistory[turn] == "")
        {
            MatchHistory[turn] += StringGenerator(Guess, true) + " " + N;
        }
        else
        {
            MatchHistory[turn] += "\r\n" + StringGenerator(Guess, true) + " " + N;
        }
        MatchHistoryText[turn].text = MatchHistory[turn];
        Guess = new int[0];
        yield return new WaitForEndOfFrame();
        yield return new WaitUntil(() => Input.anyKeyDown);

        if (Mode > 0)
        {
            if (turn == 0)
            {
                turn = 1;
            }
            else
            {
                turn = 0;
            }
        }
        if (Mode == 1 && turn == 1)
        {
            InfoText.text = Info[2];
            StartCoroutine(GetComponent<AIscript>().Sequence());
        }
        else
        {
            InfoText.text = Info[0];
        }

        GuessText.text = StringGenerator(Guess);
        MatchText.text = null;
    }

    private IEnumerator PlayerNumDecider()
    {
        Mode = 3;
        InfoText.text = Info[1];
        yield return new WaitUntil(() => Mode == 1);
    }

    public void Number(int n, bool AI = false)// -1: delete, 10: enter
    {
        if (n == -1 && Guess.Length != 0)
        {
            int[] G = new int[Guess.Length - 1];
            for (int i = 0; i < Guess.Length - 1; i++)
            {
                G[i] = Guess[i];
            }
            Guess = G;
            GuessText.text = StringGenerator(Guess);
        }
        else if (n == 10 && Guess.Length == DigtNum)
        {
            if (Mode < 3)
            {
                int[] s;
                if (Mode == 0 || (Mode==1&&turn==0))
                {
                    s = TwoNumberComparer(Guess, MysteryNum);
                }
                else if (Mode == 1 && turn == 1)
                {
                    s = TwoNumberComparer(Guess, PlayerNum);
                }
                else
                {
                    s = TwoNumberComparer(Guess, MysteryNum);
                }
                if (s.Length == 0)
                {
                    MatchText.text = DigtNum + "S";
                    if (MatchHistory[turn] == "")
                    {
                        MatchHistory[turn] += StringGenerator(Guess, true) + " " + DigtNum + "S";
                    }
                    else
                    {
                        MatchHistory[turn] += "\r\n" + StringGenerator(Guess, true) + " " + DigtNum + "S";
                    }
                    MatchHistoryText[turn].text = MatchHistory[turn];
                    if (Mode == 1 && turn == 1)
                    {
                        InfoText.text = Info[4];
                    }
                    else
                    {
                        InfoText.text = Info[3];
                    }
                    Mode = 1; turn = 1;
                }
                else
                {
                    string N = s[0] + "S " + s[1] + "B";
                    MatchText.text = N;
                    StartCoroutine(NextGuess(N));
                }
            }
            else
            {
                if (Mode == 3)
                {
                    PlayerNum = Guess;
                    MatchHistory[1] = "--" + StringGenerator(PlayerNum) + "--";
                    MatchHistoryText[1].text = MatchHistory[1];
                    Guess = new int[0];
                    GuessText.text = StringGenerator(Guess);
                    MatchText.text = null;
                    InfoText.text = Info[0];
                    Mode = 1;
                }
            }
        }
        else if (n != 10 && n != -1)
        {
            bool c = true;
            for (int i = 0; i < Guess.Length; i++)
            {
                if (n == Guess[i])
                {
                    if ((i != 0 || Guess.Length != DigtNum) && (i != 1 || Guess[i] != 0) || Guess.Length != DigtNum)
                    {
                        c = false;
                    }
                }
            }
            if (c)
            {
                if (Guess.Length == DigtNum)
                {
                    if(Guess[1] != 0)
                    {
                        int[] G = new int[DigtNum];
                        for (int i = 0; i < DigtNum - 1; i++)
                        {
                            G[i] = Guess[i + 1];
                        }
                        G[DigtNum - 1] = n;
                        Guess = G;
                    }
                    else
                    {
                        int[] G = new int[DigtNum - 1];
                        for (int i = 0; i < DigtNum - 2; i++)
                        {
                            G[i] = Guess[i + 2];
                        }
                        G[DigtNum - 2] = n;
                        Guess = G;
                    }
                }
                else
                {
                    if(n != 0 || Guess.Length != 0)
                    {
                        int[] G = new int[Guess.Length + 1];
                        for (int i = 0; i < Guess.Length; i++)
                        {
                            G[i] = Guess[i];
                        }
                        G[Guess.Length] = n;
                        Guess = G;
                    }
                }
            }
            GuessText.text = StringGenerator(Guess);
        }

    }

    private int[] RandomNumberGenerator()
    {
        System.Random rnd = new System.Random();
        int a = rnd.Next(1, 10);
        int b = rnd.Next(1, 10);
        if (b <= a)
        {
            b -= 1;
        }
        int c = rnd.Next(1, 9);
        if (c >= a)
        {
            if (c >= b)
            {
                c += 1;
            }
            else
            {
                if (c == a)
                {
                    c -= 1;
                }
            }
        }
        else
        {
            if (c <= b)
            {
                c -= 1;
            }
        }

        int[] n1 = new int[] { a, b, c };

        if (DigtNum == 3)
        {
            return n1;
        }
        else
        {
            int d = rnd.Next(1, 8);
            int count = 0;
            for (int i = 0; i < 3; i++)
            {
                if (d > n1[i])
                {
                    count += 2;
                }
                else if (d == n1[i])
                {
                    count += 1;
                }
            }
            switch (count)
            {
                case 0:
                    d -= 1;
                    break;
                case 1:
                    d -= 1;
                    break;
                case 3:
                    d += 1;
                    break;
                case 4:
                    d += 1;
                    break;
                case 2:
                    break;
                default:
                    d += 2;
                    break;
            }

            return new int[] { a, b, c, d };
        }
    }

    private int[] TwoNumberComparer(int[] i, int[] j)
    {
        int S = 0, B = 0;
        for(int a = 0; a < i.Length; a++)
        {
            for (int b = 0; b < j.Length; b++)
            {
                if (i[a] == j[b])
                {
                    if (a == b)
                    {
                        S++;
                    }
                    else
                    {
                        B++;
                    }
                }
            }
        }
        if (S == i.Length)
        {
            return new int[0];
        }
        return new int[] { S, B };
    }

    public int[] TwoNumberComparer2AI(int[] i)
    {
        int S = 0, B = 0;
        for (int a = 0; a < i.Length; a++)
        {
            for (int b = 0; b < PlayerNum.Length; b++)
            {
                if (i[a] == PlayerNum[b])
                {
                    if (a == b)
                    {
                        S++;
                    }
                    else
                    {
                        B++;
                    }
                }
            }
        }
        if (S == i.Length)
        {
            return new int[0];
        }
        return new int[] { S, B };
    }

    private string StringGenerator(int[] i, bool compact = false)
    {
        string s = "";
        for (int n = 0; n < i.Length; n++)
        {
            s += i[n];
            if (!compact)
            {
                s += " ";
            }
        }
        for (int n = i.Length; n < DigtNum; n++)
        {
            s += "_";
            if (!compact)
            {
                s += " ";
            }
        }
        return s;
    }

    public void End()
    {
        Application.Quit();
    }
}

public class Save
{
    public int Highscore;
    public string Player;
    public int Score;
}
