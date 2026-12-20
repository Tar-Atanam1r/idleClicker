using UnityEngine;
using System.Collections;

public class biscuitScore : MonoBehaviour
{
    public AudioSource src;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnMouseDown()
    {
        scoreManager.scoreInstance.addBiscuits(1);
        src.Play();
    }

    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            scoreManager.scoreInstance.addBiscuits(1);
            src.Play();
        }
    }
}
