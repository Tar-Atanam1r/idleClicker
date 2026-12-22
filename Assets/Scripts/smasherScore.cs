using UnityEngine;
using System.Collections;
using System;

public class smasherScore : MonoBehaviour
{
    private float smasherCount;
    public float SmasherCount
    {
        get
        {
            return smasherCount;
        }
        set
        {
            if(smasherCount != value)
            {
                float added = value - smasherCount;
                smasherCount = value;
                scoreManager.scoreInstance.increaseBPS(added * 5000f);
            }
        }
    }

    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        GameObject[] smasher = GameObject.FindGameObjectsWithTag("smasher");
        SmasherCount = smasher.Length;
    }
}
