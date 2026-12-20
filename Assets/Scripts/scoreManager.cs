using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class scoreManager : MonoBehaviour
{
    public static scoreManager scoreInstance;

    public TextMeshProUGUI scoreText;
    public float bps = 0;
    public float biscuits = 0;

    private void Awake()
    {
        scoreInstance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = biscuits.ToString() + " biscuits";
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


    void Update()
    {
        biscuits += bps * Time.deltaTime;
        scoreText.text = biscuits.ToString("F0") + " biscuits";
        
    }

}
