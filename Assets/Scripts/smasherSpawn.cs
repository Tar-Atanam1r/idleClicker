using UnityEngine;
using System.Collections;


public class smasherSpawn : MonoBehaviour
{
    public GameObject smasher;
    Transform smasherParent;

    void Awake()
    {
        smasherParent = GameObject.Find("smasherParent").transform;
    }


    void Update()
    {
        if (purchaseManager.purchaseInstance.spawnSmasher == true)
        {
            purchaseManager.purchaseInstance.SpawnSmasher(smasher, smasherParent);
            Debug.Log("smasher spawned");
            purchaseManager.purchaseInstance.spawnSmasher = false;
        }
    }
}
