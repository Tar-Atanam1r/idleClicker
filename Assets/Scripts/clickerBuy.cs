using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UIElements;

public class clickerBuy : MonoBehaviour
{
    void OnMouseDown()
    {
        if (scoreManager.scoreInstance.biscuits > 5)
        {
            purchaseManager.purchaseInstance.spawnClicker = true;
            scoreManager.scoreInstance.biscuits -= 5;
        }   

    }
}
