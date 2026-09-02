using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;



public class SelectCtrl : MonoBehaviour
{
   
    public GameObject NoEnergy;
   
   

    public void ToShop()
    {
        SceneManager.LoadScene(5);
    }
    public void CloseNoEnergy()
    {
        NoEnergy.SetActive(false);
    }
    public void ReMain()
    {
        SceneManager.LoadScene(7);
    }



}
