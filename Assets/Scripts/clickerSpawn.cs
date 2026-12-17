using UnityEngine;
using System.Collections;


public class clickerSpawn : MonoBehaviour
{
    public GameObject clicker;
    Transform clickerParent;

    void Awake()
    {
        clickerParent = GameObject.Find("clickerParent").transform;
    }


    void Update()
    {
        if (purchaseManager.purchaseInstance.spawnClicker == true)
        {
            purchaseManager.purchaseInstance.SpawnClicker(clicker, clickerParent);
            Debug.Log("clicker spawned");
            purchaseManager.purchaseInstance.spawnClicker = false;
        }
    }
}
