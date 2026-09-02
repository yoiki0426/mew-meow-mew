using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItem : MonoBehaviour
{
    public int rare, speed = 5;
    public GameObject player;
    int Soul;

    private void Start()
    {
        player = GameObject.Find("¥D¨¤");
        Debug.Log("§ì¨ìª±®a");

        if (rare == 1)
            Soul = Random.Range(50, 100);
        else if (rare == 2)
            Soul = Random.Range(200, 500);
        else
            Soul = Random.Range(650, 1000);

        GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Soul = Soul+ GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Soul;

        if (rare == 1)
            GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Rare1++;
       else if (rare == 2)
            GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Rare2++;
        else
            GameObject.Find("GameCtrl").GetComponent<LevelCtrl>().Rare3++;
    }
    private void Update()
    {

        Vector3 vector3 = player.transform.position - transform.position;
        transform.Translate(vector3.normalized * speed * Time.deltaTime);
        if (Mathf.Abs(player.transform.position.x - transform.position.x) < 0.05)
            Destroy(gameObject);
    }
}
