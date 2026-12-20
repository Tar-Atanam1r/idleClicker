using UnityEngine;
using System.Collections;
using System;

public class puncherScore : MonoBehaviour
{
    private float puncherCount;
    public float PuncherCount
    {
        get
        {
            return puncherCount;
        }
        set
        {
            if(puncherCount != value)
            {
                float added = value - puncherCount;
                puncherCount = value;
                scoreManager.scoreInstance.increaseBPS(added * 50f);
            }
        }
    }

    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        GameObject[] puncher = GameObject.FindGameObjectsWithTag("puncher");
        PuncherCount = puncher.Length;
        Debug.Log("punchers found" + puncher.Length);
    }
}
