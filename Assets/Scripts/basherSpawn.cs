using UnityEngine;
using System.Collections;


public class basherSpawn : MonoBehaviour
{
    public GameObject basher;
    Transform basherParent;

    void Awake()
    {
        basherParent = GameObject.Find("basherParent").transform;
    }


    void Update()
    {
        if (purchaseManager.purchaseInstance.spawnBasher == true)
        {
            purchaseManager.purchaseInstance.SpawnBasher(basher, basherParent);
            Debug.Log("basher spawned");
            purchaseManager.purchaseInstance.spawnBasher = false;
        }
    }
}