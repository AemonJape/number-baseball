using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIscript : MonoBehaviour
{
    private ButtonRelayer ButtonRelayer;
    private bool[] DataMassArray;
    private int[] AbleNumberArray;
    private int PossibleNumber = 648;
    private int OrgPossibleNumber;
    private int[] PossibleNumArray;

    private int FirstTurn = 1;

    private void Start()
    {
        ButtonRelayer = GetComponent<ButtonRelayer>();
        int n = 0;
        if (ButtonRelayer.DigtNum == 3)
        {
            OrgPossibleNumber = 648;
            AbleNumberArray = new int[648];
            for (int a = 1; a < 10; a++)
            {
                for (int b = 0; b < 10; b++)
                {
                    if (a != b)
                    {
                        for (int c = 0; c < 10; c++)
                        {
                            if (a !=c && c != b)
                            {
                                AbleNumberArray[n] = 100 * a + 10 * b + c;
                                n++;
                            }
                                
                        }
                    }
                }
            }
        }
        else
        {
            OrgPossibleNumber = 4536;
            AbleNumberArray = new int[4536];
            for (int a = 1; a < 10; a++)
            {
                for (int b = 0; b < 10; b++)
                {
                    if (a != b)
                    {
                        for (int c = 0; c < 10; c++)
                        {
                            if (a != c && b != c)
                            {
                                for (int d = 0; d < 10; d++)
                                {
                                    if (a != d && b != d && c != d)
                                    {
                                        AbleNumberArray[n] = 1000 * a + 100 * b + 10 * c + d;
                                        n++;
                                    }
                                }
                            }

                        }
                    }
                }
            }
        }
        PossibleNumber = OrgPossibleNumber;
        DataMassArray = new bool[PossibleNumber];
        for (int i = 0; i < DataMassArray.Length; i++)
        {
            DataMassArray[i] = true;
        }
        PossibleNumArray = AbleNumberArray;
        FirstTurn = 1;
    }

    public IEnumerator Sequence()
    {
        int k;
        if(FirstTurn == 1)
        {
            k = AbleNumberArray[0];
            FirstTurn = 0;
        }
        else
        {
            k = FindMinSTDEV();
        }
        yield return new WaitForSeconds(0.3f);
        int[] j = IntToIntArray(k);
        for (int i = 0; i < ButtonRelayer.DigtNum; i++)
        {
            ButtonRelayer.Number(j[i], true);
            yield return new WaitForSeconds(0.3f);
        }
        ButtonRelayer.Number(10, true);

        int[] l = ButtonRelayer.TwoNumberComparer2AI(j);
        if (l.Length == 0)
        {

        }
        else
        {
            EraseNotPossible(j, l);
        }
    }

    private void EraseNotPossible(int[] CompareNum,int[] SBs)
    {
        for (int i = 0; i < DataMassArray.Length; i++)
        {
            if(DataMassArray[i] == true)
            {
                int[] j = TwoNumberComparer(CompareNum, AbleNumberArray[i]);
                if (SBs[0] != j[0] || SBs[1] != j[1])
                {
                    DataMassArray[i] = false;
                    PossibleNumber --;
                }
            }
        }
        int k = PossibleNumber;
        PossibleNumArray = new int[k];
        for (int i = 0; i < DataMassArray.Length && k > 0; i++)
        {
            if (DataMassArray[i] == true)
            {
                PossibleNumArray[PossibleNumber - k] = AbleNumberArray[i];
                k --;
            }
        }
    }
    
    private int FindMinSTDEV()
    {
        int DigtNum = ButtonRelayer.DigtNum;
        int[,] j = new int[DigtNum+1, DigtNum+1];

        int[] c;
        int add = 0;
        double add2 = 0;
        double AVG,STDEV;
        double MinSTDEV=10000000;
        int MinSTDEVNum = 0;
        if (PossibleNumber > 4)
        {
            for (int a = 0; a < OrgPossibleNumber; a++)
            {
                add = 0;
                add2 = 0;
                for (int d = 0; d < DigtNum + 1; d++)
                {
                    for (int b = 0; b < DigtNum + 1; b++)
                    {
                        j[d, b] = 0;
                    }
                }
                for (int b = 0; b < PossibleNumber; b++)
                {
                    c = TwoNumberComparer(AbleNumberArray[a], PossibleNumArray[b]);
                    j[c[0], c[1]] += 1;
                }
                for (int d = 0; d < DigtNum + 1; d++)
                {
                    for (int b = 0; b < DigtNum + 1; b++)
                    {
                        add += j[d, b];
                    }
                }
                AVG = (double)add / (DigtNum + 1) / (DigtNum + 1);
                for (int n = 0; n < DigtNum + 1; n++)
                {
                    for (int m = 0; m < DigtNum - n + 1; m++)
                    {
                        add2 += (j[n, m] - AVG) * (j[n, m] - AVG);
                    }
                }
                STDEV = System.Math.Sqrt(add2 / (DigtNum + 1) / (DigtNum + 1));
                if (STDEV < MinSTDEV)
                {
                    MinSTDEV = STDEV;
                    MinSTDEVNum = AbleNumberArray[a];
                }
                else if (STDEV == MinSTDEV)
                {
                    for (int n = 0; n < PossibleNumber; n++)
                    {
                        if (AbleNumberArray[a] == PossibleNumArray[n])
                        {
                            MinSTDEVNum = PossibleNumArray[n];
                            break;
                        }
                    }
                }
            }
        }
        else
        {
            for (int a = 0; a < PossibleNumber; a++)
            {
                add = 0;
                add2 = 0;
                for (int d = 0; d < DigtNum + 1; d++)
                {
                    for (int b = 0; b < DigtNum + 1; b++)
                    {
                        j[d, b] = 0;
                    }
                }
                for (int b = 0; b < PossibleNumber; b++)
                {
                    c = TwoNumberComparer(PossibleNumArray[a], PossibleNumArray[b]);
                    j[c[0], c[1]] += 1;
                }
                for (int d = 0; d < DigtNum + 1; d++)
                {
                    for (int b = 0; b < DigtNum + 1; b++)
                    {
                        add += j[d, b];
                    }
                }
                AVG = (double)add / (DigtNum + 1) / (DigtNum + 1);
                for (int n = 0; n < DigtNum + 1; n++)
                {
                    for (int m = 0; m < DigtNum - n + 1; m++)
                    {
                        add2 += (j[n, m] - AVG) * (j[n, m] - AVG);
                    }
                }
                STDEV = System.Math.Sqrt(add2 / (DigtNum + 1) / (DigtNum + 1));
                if (STDEV < MinSTDEV)
                {
                    MinSTDEV = STDEV;
                    MinSTDEVNum = PossibleNumArray[a];
                }
            }
        }
        return MinSTDEVNum;
    }

    private double STDEV(int[,] i) //i=DigtNum*DigtNum
    {
        double add = 0;
        for(int n = 0; n < i.GetLength(0); n++)
        {
            for(int m = 0; m < i.GetLength(1); m++)
            {
                add += i[n,m];
            }
        }
        double AVG = add / i.Length;

        add = 0;
        for (int n = 0; n < i.GetLength(0); n++)
        {
            for (int m = 0; m < i.GetLength(1); m++)
            {
                add += (i[n,m] - AVG) * (i[n,m] - AVG);
            }
        }
        double STDEV = System.Math.Sqrt(add / i.Length);
        return STDEV;
    }

    private int[] TwoNumberComparer(int[] i, int k)
    {
        int[] j = IntToIntArray(k);
        int S = 0, B = 0;
        for (int a = 0; a < i.Length; a++)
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
        return new int[] { S, B };
    }

    private int[] TwoNumberComparer(int l, int k) //Calculates # of balls and strikes
    {
        int[] i = IntToIntArray(l);
        int[] j = IntToIntArray(k);
        int S = 0, B = 0;
        for (int a = 0; a < i.Length; a++)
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
        return new int[] { S, B };
    }

    private int[] IntToIntArray(int i)// 4357->[4,3,5,7]
    {
        int[] j = new int[(int)System.Math.Floor(System.Math.Log10(i)) + 1];

        for (int n = 0; n < j.Length; n++)
        {
            j[j.Length - 1 - n] = i % 10;
            i = (i - i % 10) / 10;
        }
        return j;
    }
}
