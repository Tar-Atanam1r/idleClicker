using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UIElements;

public class clickerBuy : MonoBehaviour
{
    public GameObject clicker;
    public Transform clickerParent;

    void OnMouseDown()
    {
        if (scoreManager.instance.biscuits > 5)
        {
            Vector3 spawnPos = new Vector3(Random.Range(-7.5f, -3f), Random.Range(1.75f, -1.75f), 0f);
            while (GameObject.FindGameObjectsWithTag("clicker").Length < 2)
            {

                while (Physics.OverlapSphere(spawnPos, 1f).Length > 0)
                {
                    spawnPos = new Vector3(Random.Range(-7.5f, -3f), Random.Range(1.75f, -1.75f), 0f);
                }
            }
            Instantiate(clicker, spawnPos, Quaternion.identity);
            scoreManager.instance.biscuits -= 5;
        }

    }
}
