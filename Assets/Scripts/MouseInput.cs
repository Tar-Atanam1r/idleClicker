using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class MouseInput : MonoBehaviour
{
    public bool leftClicked;
    public Vector3 mousePos;

    // Update is called once per frame
    void Update()
    {
        mousePos = Input.mousePosition;
        
        if(Input.GetMouseButtonDown(0))
        {
            leftClicked = true;
            Debug.Log("left button clicked");
        }
    }

}
