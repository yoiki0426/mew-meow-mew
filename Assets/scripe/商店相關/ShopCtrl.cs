using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ShopCtrl : MonoBehaviour
{
    [Header("")]
    public GameObject UpgradeShop;
    public GameObject ItemShop;
    public GameObject TailShop;
    public GameObject messageBox;
    public Text MessageBoxtText;
    int NowShop = 1;

    [Header("笆礶")]
    public Animator UpgradeAnimator;
    public Animator ItemAnimator;
    public Animator TailAnimator;

    [Header("坝┍")]
    public Text SoulCount;
    public Text TailCount;

    [Header("艶活坝┍")]
    public Text HPLVUP;
    public Text HPNowLV;
    public Text ShootUp;
    public Text ShootNowLV;
    public Text SoulGetUP;
    public Text SoulNowLV;
    public int Soul;
    public int Tail;

    [Header("锣矹坝┍")]
    public Transform Canva_shop;
    public GameObject rare1;
    public GameObject rare1Slot;
    public GameObject rare2;
    public GameObject rare2Slot;
    public GameObject rare3;
    public GameObject rare3Slot;
    CatData[] catDatas;
    int ID;
    Transform transform;
    public Button button;
    public GameObject NowCacha;


    public void ReMain()
    {
        SceneManager.LoadScene(7);
    }
    private void Start()
    {
        if (!PlayerPrefs.HasKey("HP"))
            PlayerPrefs.SetInt("HP", 3);
        if (!PlayerPrefs.HasKey("ShootRange"))
            PlayerPrefs.SetInt("ShootRange", 10);
        if (!PlayerPrefs.HasKey("SoulUP"))
            PlayerPrefs.SetInt("SoulUP", 100);

        Soul = PlayerPrefs.GetInt("Soul");
        Tail = PlayerPrefs.GetInt("Tail");

        SoulCount.text = Soul.ToString();
        TailCount.text = Tail.ToString();

        Soul = PlayerPrefs.GetInt("Soul");

        catDatas = Resources.LoadAll<CatData>("Cat");

        UpShopSetting();
    }

    #region 坝┍ち传
    public void Upgrade()
    {
        if (NowShop != 1)
        {
            if (NowShop == 2)
            {
                ItemShop.SetActive(false);
                ItemAnimator.SetBool("is", true);
            }
            else
            {
                TailShop.SetActive(false);
                TailAnimator.SetBool("is", true);
            }
            UpgradeAnimator.SetBool("is", false);
            UpgradeShop.SetActive(true);
            NowShop = 1;
        }

        UpShopSetting();
    }
    public void ToItemShop()
    {
        if (NowShop != 2)
        {
            if (NowShop == 1)
            {
                UpgradeShop.SetActive(false);
                UpgradeAnimator.SetBool("is", true);
            }
            else
            {
                TailShop.SetActive(false);
                TailAnimator.SetBool("is", true);
            }
            ItemAnimator.SetBool("is", false);
            ItemAnimator.SetBool("open", true);
            ItemShop.SetActive(true);
            NowShop = 2;
        }
    }
    public void ToTailShop()
    {
        if (NowShop != 3)
        {
            if (NowShop == 1)
            {
                UpgradeShop.SetActive(false);
                UpgradeAnimator.SetBool("is", true);
            }
            else
            {
                ItemShop.SetActive(false);
                ItemAnimator.SetBool("is", true);
            }
            TailAnimator.SetBool("is", false);
            TailAnimator.SetBool("open", true);
            TailShop.SetActive(true);
            NowShop = 3;
        }
    }
    #endregion

    #region  ど坝┍
    public void HPUP()
    {
        switch (PlayerPrefs.GetInt("HP"))
        {

            case 3:
                if (Soul >= 2500)
                {
                    PlayerPrefs.SetInt("HP", 4);
                    Soul -= 2500;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    HPLVUP.text = "禣艶活:  5000";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    HPNowLV.text = "ヘ玡单: 2";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 4:
                if (Soul >= 5000)
                {
                    PlayerPrefs.SetInt("HP", 5);
                    Soul -= 5000;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    HPLVUP.text = "禣艶活:  7500";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    HPNowLV.text = "ヘ玡单: 3";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 5:
                if (Soul >= 7500)
                {
                    PlayerPrefs.SetInt("HP", 6);
                    Soul -= 7500;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    HPLVUP.text = "禣艶活:  10000";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    HPNowLV.text = "ヘ玡单: 4";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 6:
                if (Soul >= 10000)
                {
                    PlayerPrefs.SetInt("HP", 7);
                    Soul -= 10000;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    HPLVUP.text = "禣艶活:  12500";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    HPNowLV.text = "ヘ玡单: 5";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 7:
                if (Soul >= 12500)
                {
                    PlayerPrefs.SetInt("HP", 8);
                    Soul -= 12500;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    HPLVUP.text = "笷程蔼单";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    HPNowLV.text = "ヘ玡单: 6";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 8:
                break;
        }
    }

    public void ShootRangeUp()
    {
        switch (PlayerPrefs.GetInt("ShootRange"))
        {

            case 10:
                if (Soul >= 5000)
                {
                    PlayerPrefs.SetInt("ShootRange", 15);
                    Soul -= 5000;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    ShootUp.text = "禣艶活:  7500";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    ShootNowLV.text = "ヘ玡单: 2";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 15:
                if (Soul >= 7500)
                {
                    PlayerPrefs.SetInt("ShootRange", 20);
                    Soul -= 7500;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    ShootUp.text = "禣艶活:  10000";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    ShootNowLV.text = "ヘ玡单: 3";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 20:
                if (Soul >= 10000)
                {
                    PlayerPrefs.SetInt("ShootRange", 25);
                    Soul -= 10000;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    ShootUp.text = "笷程蔼单";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    ShootNowLV.text = "ヘ玡单: 4";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
        }
    }

    public void SoulGetUp()
    {
        switch (PlayerPrefs.GetInt("SoulUP"))
        {

            case 100:
                if (Soul >= 2500)
                {
                    PlayerPrefs.SetInt("SoulUP", 105);
                    Soul -= 2500;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    SoulGetUP.text = "禣艶活:  5000";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    SoulNowLV.text = "ヘ玡单: 2";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 105:
                if (Soul >= 5000)
                {
                    PlayerPrefs.SetInt("SoulUP", 110);
                    Soul -= 5000;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    SoulGetUP.text = "禣艶活:  10000";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    SoulNowLV.text = "ヘ玡单: 3";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 110:
                if (Soul >= 10000)
                {
                    PlayerPrefs.SetInt("SoulUP", 115);
                    Soul -= 10000;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    SoulGetUP.text = "禣艶活:  15000";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    SoulNowLV.text = "ヘ玡单: 4";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
            case 115:
                if (Soul >= 15000)
                {
                    PlayerPrefs.SetInt("SoulUP", 120);
                    Soul -= 15000;
                    SoulCount.text = Soul.ToString();
                    PlayerPrefs.SetInt("Soul", Soul);
                    SoulGetUP.text = "笷程蔼单";

                    messageBox.SetActive(true);
                    MessageBoxtText.text = "どΘ";
                    SoulNowLV.text = "ヘ玡单: 5";
                }
                else
                {
                    messageBox.SetActive(true);
                    MessageBoxtText.text = "艶活ぃì";
                }
                break;
        }
    }

    #endregion

    public void MessageBoxClose()
    {
        messageBox.SetActive(false);
    }
    public void ResetLV()
    {
        PlayerPrefs.DeleteKey("HP");
        PlayerPrefs.DeleteKey("ShootRange");
        PlayerPrefs.DeleteKey("SoulUP");

        PlayerPrefs.SetInt("HP", 3);
        PlayerPrefs.SetInt("ShootRange", 10);
        PlayerPrefs.SetInt("SoulUP", 100);

        UpShopSetting();
    }

    public void Respawn()
    {
        if (Soul >= 1900)
        {
            Soul -= 1900;
            PlayerPrefs.SetInt("Soul", Soul);
            SoulCount.text = Soul.ToString();
        }
        else
            messageBox.SetActive(true);

    }
    public void AddSoul()
    {
        Soul += 10000;
        PlayerPrefs.SetInt("Soul", Soul);
        SoulCount.text = Soul.ToString();

    }
    public void AddTail()
    {
        Tail = 0;
        PlayerPrefs.SetInt("Tail", Tail);
        TailCount.text = Tail.ToString();

    }
    void UpShopSetting()
    {
        #region  ﹀秖基
        if (PlayerPrefs.GetInt("HP") == 3)
        {
            HPLVUP.text = "禣艶活:  2500";
            HPNowLV.text = "ヘ玡单: 1";
        }
        else if (PlayerPrefs.GetInt("HP") == 4)
        {
            HPLVUP.text = "禣艶活:  5000";
            HPNowLV.text = "ヘ玡单: 2";
        }
        else if (PlayerPrefs.GetInt("HP") == 5)
        {
            HPLVUP.text = "禣艶活:  7500";
            HPNowLV.text = "ヘ玡单: 3";
        }
        else if (PlayerPrefs.GetInt("HP") == 6)
        {
            HPLVUP.text = "禣艶活:  10000";
            HPNowLV.text = "ヘ玡单: 4";
        }
        else if (PlayerPrefs.GetInt("HP") == 7)
        {
            HPLVUP.text = "禣艶活:  12500";
            HPNowLV.text = "ヘ玡单: 5";
        }
        else
        {
            HPLVUP.text = "笷程蔼单";
            HPNowLV.text = "ヘ玡单: 6";
        }
        #endregion

        #region 甮祘基
        if (PlayerPrefs.GetInt("ShootRange") == 10)
        {
            ShootUp.text = "禣艶活:  5000";
            ShootNowLV.text = "ヘ玡单: 1";
        }
        else if (PlayerPrefs.GetInt("ShootRange") == 15)
        {
            ShootUp.text = "禣艶活:  7500";
            ShootNowLV.text = "ヘ玡单: 2";
        }
        else if (PlayerPrefs.GetInt("ShootRange") == 20)
        {
            ShootUp.text = "禣艶活:  10000";
            ShootNowLV.text = "ヘ玡单: 3";
        }
        else
        {
            ShootUp.text = "笷程蔼单";
            ShootNowLV.text = "ヘ玡单: 4";
        }
        #endregion

        #region Θ基
        if (PlayerPrefs.GetInt("SoulUP") == 100)
        {
            SoulGetUP.text = "禣艶活:  2500";
            SoulNowLV.text = "ヘ玡单: 1";
        }
        else if (PlayerPrefs.GetInt("SoulUP") == 105)
        {
            SoulGetUP.text = "禣艶活:  5000";
            SoulNowLV.text = "ヘ玡单: 2";
        }
        else if (PlayerPrefs.GetInt("SoulUP") == 110)
        {
            SoulGetUP.text = "禣艶活:  10000";
            SoulNowLV.text = "ヘ玡单: 3";
        }
        else if (PlayerPrefs.GetInt("SoulUP") == 115)
        {
            SoulGetUP.text = "禣艶活:  15000";
            SoulNowLV.text = "ヘ玡单: 4";
        }
        else
        {
            SoulGetUP.text = "笷程蔼单";
            SoulNowLV.text = "ヘ玡单: 5";
        }
        #endregion
    }

    #region 锣矹
    public void rare1_1()
    {
        if (Soul >= 400)
        {
            SoulReduce(400);
            NowCacha = Instantiate(rare1, Canva_shop);
            button = NowCacha.transform.GetChild(1).gameObject.GetComponent<Button>();
            button.onClick.AddListener(GachaEnd);
            GameObject game = NowCacha.transform.GetChild(0).gameObject;

            transform = game.transform;
            Gacha(1, 1, 1, 7);
        }
        else
            MessageBoxClose();
    }
    public void rare1_11()
    {
        if (Soul >= 4000)
        {
            SoulReduce(4000);
            NowCacha = Instantiate(rare1, Canva_shop);
            button = NowCacha.transform.GetChild(1).gameObject.GetComponent<Button>();
            button.onClick.AddListener(GachaEnd);
            GameObject game = NowCacha.transform.GetChild(0).gameObject;

            transform = game.transform;
            Gacha(1, 11, 1, 7);
        }
        else
            messageBox.SetActive(true);
    }
    public void rare2_1()
    {
        if (Soul >= 3600)
        {
            SoulReduce(3600);
            NowCacha = Instantiate(rare2, Canva_shop);
            button = NowCacha.transform.GetChild(1).gameObject.GetComponent<Button>();
            button.onClick.AddListener(GachaEnd);
            GameObject game = NowCacha.transform.GetChild(0).gameObject;

            transform = game.transform;
            Gacha(2, 1, 11, 15);
        }
        else
            messageBox.SetActive(true);
    }
    public void rare2_11()
    {
        if (Soul >= 36000)
        {
            SoulReduce(36000);
            NowCacha = Instantiate(rare2, Canva_shop);
            button = NowCacha.transform.GetChild(1).gameObject.GetComponent<Button>();
            button.onClick.AddListener(GachaEnd);
            GameObject game = NowCacha.transform.GetChild(0).gameObject;

            transform = game.transform;
            Gacha(2, 11, 11, 15);
        }
        else
            messageBox.SetActive(true);
    }
    public void rare3_1()
    {
        if (Soul >= 7500)
        {
            SoulReduce(7500);
            NowCacha = Instantiate(rare2, Canva_shop);
            button = NowCacha.transform.GetChild(1).gameObject.GetComponent<Button>();
            button.onClick.AddListener(GachaEnd);
            GameObject game = NowCacha.transform.GetChild(0).gameObject;

            transform = game.transform;
            Gacha(3, 1, 18, 20);
        }
        else
            messageBox.SetActive(true);
    }
    public void rare3_11()
    {
        if (Soul >= 75000)
        {
            SoulReduce(75000);
            NowCacha = Instantiate(rare2, Canva_shop);
            button = NowCacha.transform.GetChild(1).gameObject.GetComponent<Button>();
            button.onClick.AddListener(GachaEnd);
            GameObject game = NowCacha.transform.GetChild(0).gameObject;

            transform = game.transform;
            Gacha(3, 11, 18, 20);
        }
        else
            messageBox.SetActive(true);
    }

    public void GachaEnd()
    {
        Destroy(NowCacha);
    }

    void SoulReduce(int i)
    {
        Soul -= i;
        PlayerPrefs.SetInt("Soul", Soul);
        SoulCount.text = Soul.ToString();
    }

    #region ネΘ窟珆
    void Gacha(int Rare, int Count, int min, int max)
    {
        for (int i = 1; i <= Count; i++)
        {
            Debug.Log("for");
            ID = Random.Range(min, max);
            foreach (CatData cats in catDatas)
            {
                Debug.Log("foreach");
                if (ID == cats.ID)
                {
                    Debug.Log("ネΘ");
                    if (Rare == 1)
                    {
                        GameObject game = Instantiate(rare1Slot, transform);
                        game = game.transform.GetChild(0).gameObject;
                        game.GetComponent<Image>().sprite = cats.sprite;

                        Debug.Log("1111");
                        cats.HasCat = true;
                        cats.Count++;

                        break;
                    }
                    else if (Rare == 2)
                    {
                        GameObject game = Instantiate(rare2Slot, transform);
                        game = game.transform.GetChild(0).gameObject;
                        game.GetComponent<Image>().sprite = cats.sprite;

                        if (!cats.HasCat)
                        {
                            cats.HasCat = true;
                        }
                        cats.Count++;

                        break;
                    }
                    else
                    {
                        GameObject game = Instantiate(rare3Slot, transform);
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
    }
    #endregion

    #endregion

}
