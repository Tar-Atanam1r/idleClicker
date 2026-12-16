using UnityEngine;
using System.Collections;
using System;

public class clickerScore : MonoBehaviour
{
    int clickerCount;
    int ClickerCount
    {
        get => clickerCount;
        set
        {
            int added = value - clickerCount;
            clickerCount = value;
            scoreManager.instance.increaseBPS(added * 0.5f);
        }
    }
    // Update is called once per frame
    void Update()
    {
        GameObject[] clicker = GameObject.FindGameObjectsWithTag("clicker");
        ClickerCount = clicker.Length;
    }
}
