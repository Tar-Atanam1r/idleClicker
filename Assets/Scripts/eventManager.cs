using System.Collections;
using UnityEngine;

public class eventManager : MonoBehaviour
{
    public static eventManager eventInstance;
    public bool eventStart;
    public float targetEventTime;
    public bool eventRunning;
    float nextfall;

    private void Awake()
    {
        eventInstance = this;
    }

    void Start()
    {
        targetEventTime = 0f;
        eventStart = false;
        eventRunning = false;

    }

    void Update()
    {
        targetEventTime -= Time.deltaTime;
        if (targetEventTime > 0f)
        {
            eventRunning = true;
        }
        else
        {
            eventRunning = false;
            eventStart = false;
        }


    }

    IEnumerator wait(float timetowait)
    {
        yield return new WaitForSeconds(timetowait);
    }

    public void fallEvent(GameObject objectParam, Transform objectParamParent)
    {
        if (eventRunning && Time.time >= nextfall)
        {
            nextfall = Time.time + 1f;
            Debug.Log("this should be cookies falling from the sky");
            Vector3 spawnPos = new Vector3(Random.Range(-8.5f, 8.5f), 4.75f, 0f) ;
            Instantiate(objectParam, spawnPos, Quaternion.identity, objectParamParent);
            wait(1f);
        }
    }
    
}
