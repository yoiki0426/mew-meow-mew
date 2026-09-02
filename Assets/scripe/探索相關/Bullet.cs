using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    Rigidbody2D rigidbody2D;
    float distance, main, ShootRange;
   

    void Start()
    {
        main = GameObject.Find("еDид").transform.position.x;
        rigidbody2D = GetComponent<Rigidbody2D>();
        rigidbody2D.velocity = transform.right * speed;
        ShootRange = PlayerPrefs.GetInt("ShootRange")%10 +5f;
    }

    private void Update()
    {

        distance = transform.position.x - main;
        Debug.Log(distance);

        if (distance > ShootRange || distance < -ShootRange)
        {
            Destroy(gameObject);
        }
    }

    
}
