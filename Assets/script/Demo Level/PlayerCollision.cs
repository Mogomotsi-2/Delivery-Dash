using System;

using UnityEngine;

public class PlayerCollision2D : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Taxi"))
        {
            Debug.Log("Bike hit the taxi!");

            // Example: stop the bike
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }


        else




        if (collision.gameObject.CompareTag("Taxi"))
        {
            // knock taxi away
            Rigidbody2D taxiRb = collision.gameObject.GetComponent<Rigidbody2D>();
            taxiRb.AddForce(Vector2.right * 300);

            // destroy after delay
            Destroy(collision.gameObject, 1f);
        }
    }
    
}
