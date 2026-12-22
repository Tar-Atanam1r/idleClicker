using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class pickupEvent : MonoBehaviour
{
    public GameObject pickup;
    Transform eventparent;
    SpriteRenderer sprite;
    Collider2D collider;

    float waitTime = 30f;
    float visibleTime = 3f;
    bool isVisible;
    float timer;


    void Awake()
    {
        eventparent = GameObject.Find("eventParent").transform;
        sprite = GetComponent<SpriteRenderer>();
        collider = GetComponent<Collider2D>();
    }

    void Start()
    {
        setVisible(false);
        timer = waitTime;
    }
    void OnMouseDown()
    {
        eventManager.eventInstance.eventStart = true;
        eventManager.eventInstance.targetEventTime = 10f;
        setVisible(false);
        Debug.Log("event started");
    }

    void setVisible(bool choice)
    {
        isVisible = choice;
        sprite.enabled = choice;
        collider.enabled = choice;

        Vector3 spawnPos = new Vector3(Random.Range(-8.45f, 8.3f), Random.Range(4.5f, -4.5f), 0f);
        transform.position = spawnPos;
    }

    void Update()
    {
        if (eventManager.eventInstance.eventStart == false)
        {
            timer -= Time.deltaTime;
            if (timer < 0f)
            {
                setVisible(isVisible == false);
                if (isVisible)
                {
                    timer = visibleTime;
                }
                else
                {
                    timer = waitTime;
                }
            }
        }


        
        
        if (eventManager.eventInstance.eventStart == true)
        {
            eventManager.eventInstance.fallEvent(pickup, eventparent);
            Debug.Log("Event triggered");
        }
    }
}
