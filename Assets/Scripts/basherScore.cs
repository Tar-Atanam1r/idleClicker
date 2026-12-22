using UnityEngine;
using System.Collections;
using System;

public class basherScore : MonoBehaviour
{
    private float basherCount;
    public float BasherCount
    {
        get
        {
            return basherCount;
        }
        set
        {
            if (basherCount != value)
            {
                float added = value - basherCount;
                basherCount = value;
                scoreManager.scoreInstance.increaseBPS(added * 50000f);
            }
        }
    }

    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        GameObject[] basher = GameObject.FindGameObjectsWithTag("basher");
        BasherCount = basher.Length;
    }
}
