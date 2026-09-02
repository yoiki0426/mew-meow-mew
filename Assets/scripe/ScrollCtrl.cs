using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;


public class ScrollCtrl : MonoBehaviour,IEndDragHandler
{
    [SerializeField] int maxPage;
    [SerializeField] int ToPage;
    Vector3 targetPot;
    [SerializeField] Vector3 PageStep;
    [SerializeField] RectTransform rectTransform;
    [SerializeField] float tweenTime;
    [SerializeField] LeanTweenType leanTween;
    float Drag;
    public GameObject NoEnergy;
    private void Awake()
    {
        ToPage = 1;
        targetPot = rectTransform.localPosition;
        Drag = Screen.width / 15;
    }
    public void NextLevel()
    {
        if (ToPage < maxPage)
        {
            ToPage++;
            targetPot += PageStep;
            MoveToLevel();
        }
    }
    public void PreviousLevel()
    {
        if (ToPage > 1)
        {
            ToPage--;
            targetPot -= PageStep;
            MoveToLevel();
        }
    }
    void MoveToLevel()
    {
        rectTransform.LeanMoveLocal(targetPot, tweenTime).setEase(leanTween);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (Mathf.Abs(eventData.position.x - eventData.pressPosition.x) > Drag)//如果eventData.position.x(滑動結束位置) - eventData.pressPosition.x(滑動開始位置) 大於設置的變量
        {
            if (eventData.position.x > eventData.pressPosition.x)
                PreviousLevel();
            else
                NextLevel();
        }
        else
            MoveToLevel();
    }

    public void Explore()
    {
        if (GameObject.Find("GameCtrl").GetComponent<EnergyRecover>().NowEnergy>0)
        {
           GameObject.Find("GameCtrl").GetComponent<EnergyRecover>().NowEnergy--;
            PlayerPrefs.SetInt("Energy", GameObject.Find("GameCtrl").GetComponent<EnergyRecover>().NowEnergy);
            SceneManager.LoadScene(ToPage);
        }
        else
        {
            NoEnergy.SetActive(true);
        }
       
    }
}
