using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMove : MonoBehaviour
{
    #region 舊
    /* Rigidbody2D rigidbody2D;
     Vector2 Movement;
     public float speed ;
     public Joystick joystick;
     public bool right = false;
     int up;
     public Animator animator;

     void Start()
     {
         rigidbody2D = GetComponent<Rigidbody2D>();
         if (!PlayerPrefs.HasKey("ShootRange"))
             PlayerPrefs.SetInt("ShootRange", 1);
         up = PlayerPrefs.GetInt("ShootRange");

         if (!PlayerPrefs.HasKey("Speed"))
             PlayerPrefs.SetInt("Speed", 1);

         if (PlayerPrefs.GetInt("Speed") == 1)
             speed = 6;
         else if (PlayerPrefs.GetInt("Speed") == 2)
             speed = 6.3f;
         else if(PlayerPrefs.GetInt("Speed") == 3)
             speed = 6.5f;
         else if (PlayerPrefs.GetInt("Speed") == 4)
             speed = 6.7f;
         else
             speed = 7f;


     }
     void Update()
     {
         Movement.x = joystick.Horizontal;
         Movement.y = joystick.Vertical;

         animator.SetFloat("Horizontal", Movement.x);
         animator.SetFloat("Vertical", Movement.y);
         animator.SetFloat("speed", Movement.sqrMagnitude);

         if (Mathf.Abs(Movement.y) >= Mathf.Abs(Movement.x) && right)
             Flip();
         else if (Mathf.Abs(Movement.y) <= Mathf.Abs(Movement.x) && Movement.x > 0 && right)
             Flip();
         else if (Mathf.Abs(Movement.y) <= Mathf.Abs(Movement.x) && Movement.x < 0 && !right)
             Flip();

     }

     private void FixedUpdate()
     {
         rigidbody2D.MovePosition(rigidbody2D.position + Movement * speed * Time.fixedDeltaTime);

     }

     void Flip()
     {
         right = !right;
         transform.Rotate(0f, 180f, 0f);
     }*/

    #endregion

    Rigidbody2D rigidbody2D;
    public float JumpForce; //跳躍的力
    public int NowPoint = 2, JumpCount = 0;
    bool JumpOff = false, NowJump = false, NowFall = false, Stop = false; //確認是否能跳躍
    int HP;

    public Collider2D Ground1, Ground2, Ground3;

    public Animator animator;
    GameObject GameCtrl;


    private void Start()
    {
        GameCtrl = GameObject.Find("GameCtrl");
        rigidbody2D = GetComponent<Rigidbody2D>();

        HP = 100;
        Ground3 = GameObject.Find("地板3").GetComponent<Collider2D>();
        Ground2 = GameObject.Find("地板2").GetComponent<Collider2D>();
        Ground1 = GameObject.Find("地板1").GetComponent<Collider2D>();
    }
    private void Update()
    {
        Stop = GameCtrl.GetComponent<LevelCtrl>().Stop;

        if (Stop)
            animator.SetBool("Stop", true);
      

        if (JumpCount > 1)
            JumpOff = true;


        if (NowJump || NowFall)
        {
            if (NowPoint == 1)
            {
                if (gameObject.transform.position.y >= 849.47)
                {
                    Ground1.isTrigger = false;
                    NowFall = false;
                }
            }
            else if (NowPoint == 2)
            {
                if (gameObject.transform.position.y >= 851.83)
                {
                    Ground2.isTrigger = false;
                    NowJump = false;
                    NowFall = false;
                }
            }
            else
            {
                if (gameObject.transform.position.y >= 854.56)
                {
                    Ground3.isTrigger = false;
                    NowJump = false;
                }
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        JumpCount = 0;
        JumpOff = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag=="Obstacle")
        {
            HP = HP - 100/ PlayerPrefs.GetInt("HP");
            GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().nowHP = HP;
            gameObject.GetComponent<SpriteRenderer>().color = new Color32(255, 136, 136, 255);
            Invoke("ColorChange", 0.5f);
        }
    }
    public void Jump()
    {
        if (!JumpOff)
        {
            if (NowPoint == 1)
            {
                NowPoint++;
                Ground2.isTrigger = true;
                NowJump = true;
            }
            else if (NowPoint == 2)
            {
                NowPoint++;
                Ground3.isTrigger = true;
                NowJump = true;
            }
            else
            {
                NowJump = true;
            }

            JumpCount++;
            rigidbody2D.velocity = Vector2.up * JumpForce;
        }
    }
    public void Fall()
    {
        if (NowPoint == 3)
        {
            NowPoint--;
            NowFall = true;
            Ground3.isTrigger = true;
        }
        else if (NowPoint == 2)
        {
            NowPoint--;
            NowFall = true;
            Ground2.isTrigger = true;
        }
    }

    void ColorChange()
    {
        gameObject.GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255, 255);
    }
}
