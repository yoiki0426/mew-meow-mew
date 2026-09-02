using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BookCtrl : MonoBehaviour
{
    public GameObject Identity1;
    public GameObject Identity3;
    public GameObject page1;
    public GameObject page2;
    public GameObject page3;

    public void ReturnBook()
    {
        Identity1.SetActive(false);
        Identity3.SetActive(false);

    }
    public void ReMain()
    {
        SceneManager.LoadScene(7);
    }
    public void ToPage1()
    {
        page2.SetActive(false);
        page3.SetActive(false);
        page1.SetActive(true);
    }
    public void ToPage2()
    {
        page1.SetActive(false);
        page3.SetActive(false);
        page2.SetActive(true);
    }
    public void ToPage3()
    {
        page1.SetActive(false);
        page2.SetActive(false);
        page3.SetActive(true);
    }

}
