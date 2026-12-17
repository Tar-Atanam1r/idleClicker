using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class clickerBuy : MonoBehaviour
{
    public GameObject clicker;
    public Transform clickerParent;

    void OnMouseDown()
    {
        if (scoreManager.instance.biscuits > 5)
        {
            Instantiate(clicker);
            scoreManager.instance.biscuits -= 5;
        }

    }
}
