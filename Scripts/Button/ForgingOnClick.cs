using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ForgingOnClick : MonoBehaviour
{
    //锻造物品名称
    private string forgingName;
    //记录要锻造的数量
    private int quantity = 1;
    //显示锻造数量
    private string quantity_text;
    //获取锻造数量显示的物体
    public GameObject quantity_object;
    private Text quantity_object_text;


    //增加锻造数量


    private void Start()
    {
        //获取锻造的物品的名称
        forgingName = transform.Find("Weapons_name").GetComponent<Text>().text;
        //初始显示
        quantity_text = "制作x" + quantity.ToString();
        quantity_object_text = quantity_object.transform.Find("QuantityText").gameObject.GetComponent<Text>();
        quantity_object_text.text = quantity_text;
    }

    //增加按钮
    public void IncreaseOnClick()
    {
        quantity += 1;
        quantity_text = "制作x" + quantity.ToString();
        quantity_object_text.text = quantity_text;

        ForgingWatchManager.instance.ResponseIncreaseEvents();
    }
    //减少按钮
    public void DecreaseOnClick()
    {
        if(quantity != 1)
        {
            quantity -= 1;
            quantity_text = "制作x" + quantity.ToString();
            quantity_object_text.text = quantity_text;

            ForgingWatchManager.instance.ResponseDecreaseEvents();
        }
    }
    //确认锻造按钮,向数据库添加数据，更新背包物品
    public void ConfirmOnClick()
    {
        ForgingWatchManager.instance.ResponseConfirmEvents(quantity);
    }
}
