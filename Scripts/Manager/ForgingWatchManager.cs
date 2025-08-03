using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForgingWatchManager : MonoBehaviour
{
    //获取锻造表位置
    public GameObject focPoint;
    //是否可以制造物品
    public bool isAllow = false;

    public static ForgingWatchManager instance { get; private set; }
    private void Awake()
    {
        instance = this;
    }



    public void ResponseIncreaseEvents()
    {
        focPoint.GetComponent<Forging_Click_Events>().IncreaseEvents();
    }
    public void ResponseDecreaseEvents() 
    {
        focPoint.GetComponent<Forging_Click_Events>().DecreaseEvents();
    }
    public void ResponseConfirmEvents(int quantity) 
    {
        isAllow = focPoint.GetComponent<Forging_Click_Events>().isAllow();
        if(isAllow == true)
        {
            focPoint.GetComponent<Forging_Click_Events>().ConfirmEvents(quantity);
        }
        else
        {
            return;
        }
    }

}
