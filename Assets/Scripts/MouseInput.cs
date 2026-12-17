using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class MouseInput : MonoBehaviour
{
    public Vector3 mousePos;

    // Update is called once per frame
    void Update()
    {
        mousePos = Input.mousePosition;
        
        if(Input.GetMouseButtonDown(0))
        {
            //Debug.Log("left button clicked");
        }
    }

}
