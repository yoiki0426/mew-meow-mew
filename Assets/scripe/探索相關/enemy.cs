using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public int Rare ;
    public GameObject dropItem, DropSoul;

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.tag == "Bullet")
        {
            GameObject gameObject = Instantiate(dropItem, transform.position, Quaternion.identity);
            gameObject.GetComponent<DropItem>().rare = Rare;
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }
}
