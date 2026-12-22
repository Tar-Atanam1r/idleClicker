using System.Collections;
using Unity.Hierarchy;
using UnityEngine;

public class catcherScript : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sprite;
    Collider2D collider;
    Transform eventParent;
    bool isVisible;
    bool cookiesLeft;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        collider = GetComponent<Collider2D>();
        eventParent = GameObject.Find("eventParent").transform;

        setVisible(false);

    }
    void setVisible(bool choice)
    {
        isVisible = choice;
        sprite.enabled = choice;
        collider.enabled = choice;
    }

    IEnumerator wait(float time)
    {
        yield return new WaitForSeconds(time);
    }
    void Update()
    {
        if (eventParent.childCount > 0)
        {
            cookiesLeft = true;
        }
        else
        {
            cookiesLeft = false;
        }
        setVisible(eventManager.eventInstance.eventRunning || cookiesLeft);
    }

    void FixedUpdate()
    {
        if (Input.GetKey("left"))
        {
            Vector2 force = new Vector2(-70.0f, 0f);
            rb.AddForce(force);
        }

        if (Input.GetKey("right"))
        {
            Vector2 force = new Vector2(70.0f, 0f);
            rb.AddForce(force);
        }
    }
}
