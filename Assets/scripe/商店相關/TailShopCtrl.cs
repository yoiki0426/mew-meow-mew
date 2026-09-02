using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TailShopCtrl : MonoBehaviour
{
    int Tail;
    int Soul;

  
    public void TailAdd1()
    {
        BuyTail(15);
    }
    public void TailAdd2()
    {
        BuyTail(60);
    }
    public void TailAdd3()
    {
        BuyTail(130);
    }
    public void TailAdd4()
    {
        BuyTail(300);
    }
    public void TailAdd5()
    {
        BuyTail(1000);
    }

    public void SoulAdd()
    {
        Soul = gameObject.GetComponent<ShopCtrl>().Soul;
        Soul += 1000;
        gameObject.GetComponent<ShopCtrl>().Soul = Soul;
        PlayerPrefs.SetInt("Soul", Soul);
        gameObject.GetComponent<ShopCtrl>().SoulCount.text = Soul.ToString();

        BuyTail(-1);
    }

    void BuyTail(int i)
    {
        Tail = gameObject.GetComponent<ShopCtrl>().Tail;
        Tail += i;
        gameObject.GetComponent<ShopCtrl>().Tail = Tail;
        PlayerPrefs.SetInt("Tail", Tail);
        gameObject.GetComponent<ShopCtrl>().TailCount.text = Tail.ToString();
    }
}
