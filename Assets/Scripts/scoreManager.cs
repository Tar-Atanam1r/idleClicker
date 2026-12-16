using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class scoreManager : MonoBehaviour
{
    public static scoreManager instance;

    public TextMeshProUGUI scoreText;
    public float bps = 0;
    public float biscuits = 0;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = biscuits.ToString() + " biscuits";
        Time.fixedDeltaTime = 1f;
    }
    public void addBiscuits(float tempBiscuits)
    {
        biscuits += tempBiscuits;
        //scoreText.text = biscuits.ToString() + " points";
    }

    public void increaseBPS(float tempBPS)
    {
        bps += tempBPS;
    }



    void FixedUpdate()
    {
        biscuits += bps;
    }

    void Update()
    {
        scoreText.text = biscuits.ToString() + " biscuits";
        Debug.Log(bps);
        
    }

}
