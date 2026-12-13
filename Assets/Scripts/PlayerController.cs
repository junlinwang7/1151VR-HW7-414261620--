using UnityEngine;

public class PlayerController : MonoBehaviour
{
     public float speed = 6f;

     void Update()
     {
          float move = 0f;

          if (Input.GetKey(KeyCode.A) ||
              Input.GetKey(KeyCode.LeftArrow))
          {
               move = -1f;
          }

          if (Input.GetKey(KeyCode.D) ||
              Input.GetKey(KeyCode.RightArrow))
          {
               move = 1f;
          }

          Vector3 position = transform.position;

          position.x += move * speed * Time.deltaTime;

          position.x = Mathf.Clamp(position.x, -5f, 5f);

          transform.position = position;
     }
}
