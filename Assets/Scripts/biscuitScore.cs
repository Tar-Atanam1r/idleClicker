using UnityEngine;

public class biscuitScore : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnMouseDown()
    {
        scoreManager.instance.addBiscuits(1);
    }
}
