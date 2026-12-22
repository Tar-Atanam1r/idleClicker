using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UIElements;

public class smasherBuy : MonoBehaviour
{
    void OnMouseDown()
    {
        if (scoreManager.scoreInstance.biscuits > 50000)
        {
            purchaseManager.purchaseInstance.spawnSmasher = true;
            scoreManager.scoreInstance.biscuits -= 50000;
        }   

    }
}
