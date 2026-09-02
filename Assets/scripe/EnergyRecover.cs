using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class EnergyRecover : MonoBehaviour
{
    public Text EnergyCount, RecoverTime;
    public int NowEnergy;
    int Recover;
    DateTime dateTimeRecover, NowTime;
    TimeSpan timeSpan;

    void Start()
    {
        NowEnergy = PlayerPrefs.GetInt("Energy");
        Recover = PlayerPrefs.GetInt("Recover");
        dateTimeRecover = DateTime.Parse(PlayerPrefs.GetString("dateTimeRecover"));
    }


    void Update()
    {
        NowTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
        EnergyCount.text = NowEnergy.ToString();

        if (NowEnergy < 8 && Recover == 0)
        {
            Recover = 1;
            PlayerPrefs.SetInt("Recover", Recover);
            dateTimeRecover = NowTime.AddMinutes(15);
            PlayerPrefs.SetString("dateTimeRecover", dateTimeRecover.ToString("yyyy-MM-dd HH:mm:ss"));
        }
        if (Recover == 1)
            timeSpan = dateTimeRecover - NowTime;

        if (dateTimeRecover >= NowTime && Recover == 1)
        {
            RecoverTime.text = timeSpan.Minutes.ToString() + ":" + timeSpan.Seconds.ToString();
        }
        else if (dateTimeRecover < NowTime && Recover == 1)
        {
            NowEnergy++;
            PlayerPrefs.SetInt("Energy", NowEnergy);
            if (NowEnergy < 8)
            {
                dateTimeRecover = dateTimeRecover.AddMinutes(15);
            }
            else
            {
                Recover = 0;
                PlayerPrefs.SetInt("Recover", Recover);
                RecoverTime.text = "";
            }
        }
    }
}
