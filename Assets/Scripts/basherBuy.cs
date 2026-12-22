using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UIElements;

public class basherBuy : MonoBehaviour
{
    void OnMouseDown()
    {
        if (scoreManager.scoreInstance.biscuits > 1000000)
        {
            purchaseManager.purchaseInstance.spawnBasher = true;
            scoreManager.scoreInstance.biscuits -= 1000000;
        }

    }
}