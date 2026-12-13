using UnityEngine;

public class Coin : MonoBehaviour
{
     public int value = 100;
     public float fallSpeed = 4f;

     void Update()
     {
          transform.position +=
              Vector3.down * fallSpeed * Time.deltaTime;

          if (transform.position.y < -3f)
          {
               Destroy(gameObject);
          }
     }

     void OnTriggerEnter(Collider other)
     {
          if (other.CompareTag("Player"))
          {
               GameDirector director =
                   FindFirstObjectByType<GameDirector>();

               if (director != null)
               {
                    director.AddMoney(value);
               }

               Destroy(gameObject);
          }
     }
}