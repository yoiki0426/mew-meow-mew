using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainCtrl : MonoBehaviour
{
    public Text SoulCount;
    public Text TailCount;
    private void Start()
    {
        if (!PlayerPrefs.HasKey("Soul"))
            PlayerPrefs.SetInt("Soul", 0);
        if (!PlayerPrefs.HasKey("Energy"))
            PlayerPrefs.SetInt("Energy", 5);
        if (!PlayerPrefs.HasKey("Tail"))
            PlayerPrefs.SetInt("Tail", 0);
        SoulCount.text = PlayerPrefs.GetInt("Soul").ToString();
        TailCount.text = PlayerPrefs.GetInt("Tail").ToString();
    }
    public void ToExplore()
    {
        SceneManager.LoadScene(4);
    }
    public void ToShop()
    {
        SceneManager.LoadScene(5);
    }
    public void ToBook()
    {
        SceneManager.LoadScene(6);
    }

}
