using UnityEngine;
using System.Collections;
using System;

public class clickerScore : MonoBehaviour
{
    private float clickerCount;
    public float ClickerCount
    {
        get
        {
            return clickerCount;
        }
        set
        {
            if(clickerCount != value)
            {
                float added = value - clickerCount;
                clickerCount = value;
                scoreManager.scoreInstance.increaseBPS(added * 1f);
            }
        }
    }

    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        GameObject[] clicker = GameObject.FindGameObjectsWithTag("clicker");
        ClickerCount = clicker.Length;
    }
}
