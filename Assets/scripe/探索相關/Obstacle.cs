using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float MinTime, MaxTime, GenerateTime, speed;
    bool GenerateTimeReset = true, Stop = false;
    public bool ReverseGround = false;
    public GameObject enemy, CatEmeny1, CatEmeny2, CatEmeny3, Ground;
    GameObject GameCtrl;

    int Quantity, cat, line, HasLine, catRandom, RareRandom;
    void Start()
    {
        catRandom = 10;
        GameCtrl = GameObject.Find("GameCtrl");
    }


    void Update()
    {
        Stop = GameCtrl.GetComponent<LevelCtrl>().Stop;

        if (GenerateTimeReset && !Stop)
        {
            GenerateTimeReset = false;
            GenerateTime = Random.Range(MinTime, MaxTime) / 10;
            Invoke("ObstacleGenerate", GenerateTime);
        }
        speed = GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().speed;

        if (speed > 12)
        {
            MinTime = 10;
            MaxTime = 20;
        }
        if (speed > 9)
        {
            MinTime = 15;
            MaxTime = 25;
        }
    }

    void ObstacleGenerate()
    {
        Quantity = Random.Range(1, 3);
        line = Random.Range(1, 4);
        cat = Random.Range(1, 101);

        if (cat >= catRandom)
        {

            catRandom += 3;

            if (line == 1)
            {
                Instantiate(enemy, new Vector3(531, 849.5f, 0), Quaternion.identity);
                GenerateTimeReset = true;
            }
            else if (line == 2)
            {
                Instantiate(enemy, new Vector3(531, 852, 0), Quaternion.identity);
                GenerateTimeReset = true;
            }
            else
            {
                Instantiate(enemy, new Vector3(531, 854.7f, 0), Quaternion.identity);
                GenerateTimeReset = true;
            }

            if (Quantity == 2)
            {
                line = HasLine;
                line = Random.Range(1, 4);

                if (line != HasLine)
                {
                    if (line == 1)
                    {
                        Instantiate(enemy, new Vector3(531, 849.5f, 0), Quaternion.identity);
                        GenerateTimeReset = true;
                    }
                    else if (line == 2)
                    {
                        Instantiate(enemy, new Vector3(531, 852, 0), Quaternion.identity);
                        GenerateTimeReset = true;
                    }
                    else
                    {
                        Instantiate(enemy, new Vector3(531, 854.7f, 0), Quaternion.identity);
                        GenerateTimeReset = true;
                    }
                }
            }
        }
        else
        {
            catRandom = 10;
            RareRandom = Random.Range(1, 101);
            GameObject cat;
            if (RareRandom <= 80)
            {
                if (line == 1)
                {
                    cat = Instantiate(CatEmeny1, new Vector3(531, 849.5f, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 1;
                    GenerateTimeReset = true;
                }
                else if (line == 2)
                {
                    cat = Instantiate(CatEmeny1, new Vector3(531, 852, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 1;
                    GenerateTimeReset = true;
                }
                else
                {
                    cat = Instantiate(CatEmeny1, new Vector3(531, 855f, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 1;
                    GenerateTimeReset = true;
                }
            }
            else if (RareRandom <= 97)
            {
                if (line == 1)
                {
                    cat = Instantiate(CatEmeny2, new Vector3(531, 849.5f, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 2;
                    GenerateTimeReset = true;
                }
                else if (line == 2)
                {
                    cat = Instantiate(CatEmeny2, new Vector3(531, 852, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 2;
                    GenerateTimeReset = true;
                }
                else
                {
                    cat = Instantiate(CatEmeny2, new Vector3(531, 855f, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 2;
                    GenerateTimeReset = true;
                }
            }
            else
            {
                if (line == 1)
                {
                    cat = Instantiate(CatEmeny3, new Vector3(531, 849.5f, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 3;
                    GenerateTimeReset = true;
                }
                else if (line == 2)
                {
                    cat = Instantiate(CatEmeny3, new Vector3(531, 852, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 3;
                    GenerateTimeReset = true;
                }
                else
                {
                    cat = Instantiate(CatEmeny3, new Vector3(531, 855f, 0), Quaternion.identity);
                    cat.GetComponent<enemy>().Rare = 3;
                    GenerateTimeReset = true;
                }
            }

        }
    }
}
