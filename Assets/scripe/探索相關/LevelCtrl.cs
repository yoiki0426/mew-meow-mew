using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCtrl : MonoBehaviour
{
    #region 血量設定
    [Header("血量")]
    const int maxHP = 100;
    public float nowHP = maxHP;
    public RectTransform HPBar, Reduce;
    #endregion

    #region 射擊設定
    [Header("射擊")]
    public Transform firePoint;
    public GameObject bullet;
    public float shootCD;
    bool ShootSwitch = true;
    #endregion

    #region 生成設定
    [Header("生成")]
    public float speed;
    public float time;
    public float StartSpeed;
    public float acceleration;

    #endregion

    #region 結算設定
    [Header("暫停")]
    public bool Stop = false;
    public GameObject PauseMenu;
    #endregion

    #region 結算設定
    [Header("結算")]
    public int Rare1;
    public int Rare2;
    public int Rare3;
    public int Soul;
    public GameObject gameEnd;
    #endregion

    private void Start()
    {
        if (!PlayerPrefs.HasKey("HP"))
            PlayerPrefs.SetInt("HP", 3);
        if (!PlayerPrefs.HasKey("Soul"))
            PlayerPrefs.SetInt("Soul", 0);
    }
    void Update()
    {


        HPBar.sizeDelta = new Vector2(HPBar.sizeDelta.x, nowHP);//靈力條長度(黃色部分)=現在值
        if (Reduce.sizeDelta.y > HPBar.sizeDelta.y)//紅色部分追上黃色部分
            Reduce.sizeDelta += new Vector2(0, -5) * Time.deltaTime * 10;

        if (nowHP <= 0)
        {
            gameEnd.SetActive(true);
            Stop = true;
        }

    }
    private void FixedUpdate()
    {
        time = Time.timeSinceLevelLoad / acceleration;
        speed = StartSpeed + time;
    }
    public void Shoot()
    {
        if (ShootSwitch)
        {
            ShootSwitch = false;
            Instantiate(bullet, firePoint.position, firePoint.rotation);
            Invoke("ShootCoolTime", shootCD);
        }
    }

    public void ReMain()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(7);
    }
    public void ShootCoolTime()
    {
        ShootSwitch = true;
    }

    public void GamePause()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0;
    }
    public void GameStar()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

}
