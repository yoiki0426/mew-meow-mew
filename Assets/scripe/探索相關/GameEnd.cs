using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameEnd : MonoBehaviour
{
    CatData[] catDatas;
    public int Count, ID, Soul, NowCount;

    public Text SoulCount;
    public GameObject Slot, Page1, Page2;
    public Transform transform;
   

    void OnEnable()
    {
        catDatas = Resources.LoadAll<CatData>("Cat");
        NowCount = 1;
        Count = GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Rare1;
        Soul = GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Soul;
        Soul = Mathf.FloorToInt(Soul * (PlayerPrefs.GetInt("SoulUP") / 100));
        SoulCount.text = ": " + Soul.ToString();
        PlayerPrefs.SetInt("Soul", PlayerPrefs.GetInt("Soul") + Soul);
    }


    void Update()
    {
        if (NowCount == 1)
        {
          
            Debug.Log("Update");
            for (int i = 1; i <= Count; i++)
            {
                Debug.Log("for");
                ID = Random.Range(1, 7);
                RunForeach();
            }
            Count = GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Rare2;
            NowCount++;
        }
       else if (NowCount == 2 )
        {
            Debug.Log("Update");
            for (int i = 1; i <= Count; i++)
            {
                Debug.Log("for");
                ID = Random.Range(11, 15);
                RunForeach();
            }
            Count = GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Rare3;
            NowCount++;
        }
        else if(NowCount==3)
        {
            Debug.Log("Update");
            for (int i = 1; i <= Count; i++)
            {
                Debug.Log("for");
                ID = Random.Range(18, 20);
                RunForeach();
            }
            NowCount++;
        }
    }

    public void Page2_Open()
    {
        Page1.SetActive(false);
    }
    public void Page2_Close()
    {
        Page1.SetActive(true);
    }
    void RunForeach()
    {
        foreach (CatData cats in catDatas)
        {
            Debug.Log("foreach");
            if (ID == cats.ID)
            {
                Debug.Log("е═жи");
                GameObject game = Instantiate(Slot, transform);
                game = game.transform.GetChild(0).gameObject;
                game.GetComponent<Image>().sprite = cats.sprite;

                if (!cats.HasCat)
                {
                    cats.HasCat = true;
                }
                cats.Count++;

                break;
            }
        }
    }
}
