using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMove : MonoBehaviour
{
    GameObject Ground, NewGround, GameCtrl;
    float speed;
    bool reverse, Stop;
    void Start()
    {
        GameCtrl = GameObject.Find("GameCtrl");
    }

    // Update is called once per frame
    void Update()
    {
        if (!Stop)
        {
            Stop = GameCtrl.GetComponent<LevelCtrl>().Stop;
            speed = GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().speed;
            transform.position -= new Vector3(Time.deltaTime * speed, 0, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.tag != "Bullet" && gameObject.tag != "ground")
        {
            Destroy(gameObject);
        }
        if (collision.tag == "AddGround")
        {
            Ground = GameObject.Find("GameCtrl").GetComponent<Obstacle>().Ground;
            NewGround = Instantiate(Ground, new Vector3(549.48f, 852.38f, 0), Quaternion.identity);
            reverse = GameObject.Find("GameCtrl").GetComponent<Obstacle>().ReverseGround;

            if (reverse)
            {
                NewGround.GetComponent<Transform>().LeanScaleX(1.403505f, 0.01f);
            }
            GameObject.Find("GameCtrl").GetComponent<Obstacle>().ReverseGround = !reverse;

        }
        if (collision.tag == "DeleteG")
        {
            Destroy(gameObject);
        }

    }
}
