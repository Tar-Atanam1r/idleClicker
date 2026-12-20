using UnityEngine;

public class pickupScore : MonoBehaviour
{
    void OnMouseDown()
    {
        scoreManager.scoreInstance.addBiscuits((scoreManager.scoreInstance.biscuits * 0.15f));
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("catcher"))
        {
            scoreManager.scoreInstance.addBiscuits((scoreManager.scoreInstance.biscuits * 0.15f));
            Destroy(gameObject);
        }
        

    }

    private void Update()
    {
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }
}
