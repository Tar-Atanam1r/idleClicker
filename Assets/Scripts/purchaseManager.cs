using System.Net;
using TMPro;
using UnityEngine;

public class purchaseManager : MonoBehaviour
{
    public static purchaseManager purchaseInstance;
    public bool spawnClicker = false;
    public bool spawnPuncher = false;
    public bool spawnSmasher = false;
    public bool spawnBasher = false;
    public bool clickerCollision = false;

    private void Awake()
    {
        purchaseInstance = this;
    }

    public void SpawnClicker(GameObject objectParam, Transform objectParentParam)
    {
        Vector3 spawnPos = new Vector3(Random.Range(-8.5f, -3f), Random.Range(2.1f, -2.25f), 0f);
        while (Physics2D.OverlapCircleAll(spawnPos, 0.5f).Length > 0)
        {
            spawnPos = new Vector3(Random.Range(-8.5f, -3f), Random.Range(2.1f, -2.25f), 0f);
        }

        //spawnPos = new Vector3(Random.Range(-7.5f, -3f), Random.Range(1.75f, -1.75f), 0f);
        Vector3 targetCoord = new Vector3(-5.71f, -0.05f, 0f);
        Vector2 direction = targetCoord - spawnPos;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle - 110);
        Instantiate(objectParam, spawnPos, rotation, objectParentParam);
    }

    public void SpawnPuncher(GameObject objectParam, Transform objectParentParam)
    {
        Vector3 spawnPos = new Vector3(Random.Range(-7.0f, -4.0f), 3.0f, 0f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, -180f);
        Instantiate(objectParam, spawnPos, rotation, objectParentParam);
    }

    public void SpawnSmasher(GameObject objectParam, Transform objectParentParam)
    {
        Vector3 spawnPos = new Vector3(Random.Range(-7.0f, -4.0f), -3.0f, 0f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, 40f);
        Instantiate(objectParam, spawnPos, rotation, objectParentParam);
    }

    public void SpawnBasher(GameObject objectParam, Transform objectParentParam)
    {
        Vector3 spawnPos = new Vector3(-2.0f, Random.Range(1.5f, -1.5f), 0f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, 90f);
        Instantiate(objectParam, spawnPos, rotation, objectParentParam);
    }
}
