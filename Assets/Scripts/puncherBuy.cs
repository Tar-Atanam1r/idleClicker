using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UIElements;

public class puncherBuy : MonoBehaviour
{
    void OnMouseDown()
    {
        if (scoreManager.scoreInstance.biscuits > 500)
        {
            purchaseManager.purchaseInstance.spawnPuncher = true;
            scoreManager.scoreInstance.biscuits -= 500;
        }   

    }
}
