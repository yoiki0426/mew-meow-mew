using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CatDetail : MonoBehaviour, IPointerClickHandler
{
    [Header("圖鑑")]
    public CatData cat;
    public GameObject BookSprite;

    [Header("身分證")]
    public GameObject Identity;
    public GameObject IdentitySprite;
    public Text IdentityName;
    public Text IdentityPhrase;
    public Text IdentityInformation;


    private void Start()
    {
        if (cat.HasCat)
        {
            BookSprite.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("IPoint");
        if (cat.HasCat)
        {
                 IdentitySprite.GetComponent<Image>().sprite = cat.sprite;
                 IdentitySprite.GetComponent<Animator>().runtimeAnimatorController = cat.animator;
                 IdentityName.text = cat.Name;
                 IdentityPhrase.text = cat.Phrase;
                 IdentityInformation.text = cat.information;
                 Identity.SetActive(true);
            }
        
        }
    }


