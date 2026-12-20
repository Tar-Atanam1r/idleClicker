using UnityEngine;
using System.Collections;


public class puncherSpawn : MonoBehaviour
{
    public GameObject puncher;
    Transform puncherParent;

    void Awake()
    {
        puncherParent = GameObject.Find("puncherParent").transform;
    }


    void Update()
    {
        if (purchaseManager.purchaseInstance.spawnPuncher    == true)
        {
            purchaseManager.purchaseInstance.SpawnPuncher(puncher, puncherParent);
            Debug.Log("puncher spawned");
            purchaseManager.purchaseInstance.spawnPuncher = false;
        }
    }
}
