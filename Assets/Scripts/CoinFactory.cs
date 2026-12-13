using UnityEngine;

public class CoinFactory : MonoBehaviour
{
     public GameObject[] coinPrefabs;

     public float interval = 1f;
     public float speed = 4f;
     public float rate = 1f;

     public float minX = -5f;
     public float maxX = 5f;

     public float spawnY = 7f;

     private float timer = 0f;

     void Update()
     {
          timer += Time.deltaTime;

          float spawnInterval =
              interval / Mathf.Max(rate, 0.01f);

          if (timer >= spawnInterval)
          {
               timer = 0f;
               SpawnCoin();
          }
     }

     void SpawnCoin()
     {
          if (coinPrefabs.Length == 0)
               return;

          int randomIndex =
              Random.Range(0, coinPrefabs.Length);

          float randomX =
              Random.Range(minX, maxX);

          Vector3 spawnPosition =
              new Vector3(randomX, spawnY, 0f);

          GameObject coin = Instantiate(
              coinPrefabs[randomIndex],
              spawnPosition,
              Quaternion.Euler(90f, 0f, 0f)
          );

          Coin coinScript = coin.GetComponent<Coin>();

          if (coinScript != null)
          {
               coinScript.fallSpeed = speed;
          }
     }
}