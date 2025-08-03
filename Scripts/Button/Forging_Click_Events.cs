using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Forging_Click_Events : MonoBehaviour
{
    //获取建造表
    public GameObject forgingWatch;
    private GameObject forgingItem;
    private Transform Demand;
    //建造表信息
    private Image goods_Image;
    private Text goods_Possession;
    private long goods_number = 0;
    private Text goods_description;
    private Text goods_Name;
    //材料信息
    private List<Item> meterial = new List<Item>();
    private List<string> meterialItem_name = new List<string>();
    private List<int>  meterialItem_quantity = new List<int>();
    private Image meterialItem_image;
    private Text meterialItem_description;
        //材料是否足够颜色
    private float r;
    private float g;
    private float b;
    //材料数量修改
    List<int> initial_Quantity = new List<int>();
    //制造物品

    //添加锻造表
    public void AddForgingWatchToScene(Item item,List<Item> meterialList,List<int> meterial_quantitys)
    {
        // 清空旧数据
        meterial.Clear();
        meterialItem_name.Clear();
        meterialItem_quantity.Clear();
        initial_Quantity.Clear();
        r = 54f / 255f;
        g = 11f / 255f;
        b = 83f / 255f;

        foreach (Transform child in transform) 
        {
            Destroy(child.gameObject);
        }
        
        //锻造物品信息
        forgingItem = GameObject.Instantiate(forgingWatch);
        forgingItem.transform.SetParent(GameObject.Find("ForgingWatchPoint").transform, false);
        forgingItem.transform.position = transform.position;
        Demand = forgingItem.transform.Find("Demand");

        //锻造材料信息读取
        for (int i = 0;i<meterialList.Count;i++)
        {
            meterialItem_image = Demand.GetChild(i).GetComponent<Image>();
            meterialItem_description = Demand.GetChild(i).GetChild(0).GetComponent<Text>();
            
            //物品图片读取
            string meterialItem_imagePath = meterialList[i].Image.Replace("Assets/Resources/", "");
            meterialItem_image.sprite = Resources.Load<Sprite>(meterialItem_imagePath);

            //物品简介
            string description = "(" + meterialList[i].Possession.ToString() + "/" + meterial_quantitys[i].ToString() +")" + meterialList[i].Name;
            if(meterialList[i].Possession >= meterial_quantitys[i]){ meterialItem_description.color = new Color(r, g, b,1f);  }
            else { meterialItem_description.color = Color.red; }
            meterialItem_description.text = description;

            //记录材料名字和数量
            meterial.Add(meterialList[i]);
            meterialItem_name.Add(meterialList[i].Name);
            meterialItem_quantity.Add(meterial_quantitys[i]);
            initial_Quantity.AddRange(meterialItem_quantity);//深拷贝，获取初值，判断按键是否可用
        }

        goods_Image = forgingItem.transform.Find("Weapons_image").gameObject.GetComponent<Image>();
        goods_Name = forgingItem.transform.Find("Weapons_name").gameObject.GetComponent<Text>();
        goods_Possession = forgingItem.transform.Find("Weapons_possess").gameObject.GetComponent<Text>();
        goods_description = forgingItem.transform.Find("Weapons_introduce").gameObject.GetComponent<Text>();

        //锻造物品信息读取
            //读取照片
        string imagePath = item.Image.Replace("Assets/Resources/", "");
        goods_Image.sprite = Resources.Load<Sprite>(imagePath);
            //读取名字
        goods_Name.text = item.Name;
        //读取物品数量
        goods_number = item.Possession;
        goods_Possession.text = "拥有：" + goods_number;
            //读取物品简介
        goods_description.text = item.Description;
    }
    //点击增加锻造数量后，增加材料显示事件
    public void IncreaseEvents()
    {
        string description;
        for (int i = 0; i < meterial.Count;i++)
        {
            meterialItem_description = Demand.GetChild(i).GetChild(0).GetComponent<Text>();
            
            meterialItem_quantity[i] = meterialItem_quantity[i] + initial_Quantity[i];

            if (meterial[i].Possession >= meterialItem_quantity[i]) { meterialItem_description.color = new Color(r, g, b, 1f); }
            else { meterialItem_description.color = Color.red; }

            description = "(" + meterial[i].Possession.ToString() + "/" + meterialItem_quantity[i].ToString() + ")" + meterial[i].Name;
            meterialItem_description.text = description;
        }
    }
    //点击减少锻造数量后，减少材料显示事件
    public void DecreaseEvents()
    {
        string description;
        for (int i = 0; i < meterial.Count; i++)
        {
            meterialItem_description = Demand.GetChild(i).GetChild(0).GetComponent<Text>();

            meterialItem_quantity[i] = meterialItem_quantity[i] -  initial_Quantity[i];

            if (meterial[i].Possession >= meterialItem_quantity[i]) { meterialItem_description.color = new Color(r, g, b, 1f); }
            else { meterialItem_description.color = Color.red; }

            if (meterialItem_quantity[i] <= initial_Quantity[i])
            {
                meterialItem_quantity[i] = initial_Quantity[i];
                description = "(" + meterial[i].Possession.ToString() + "/" + initial_Quantity[i].ToString() + ")" + meterial[i].Name;
                meterialItem_description.text = description;
                continue;
            } 

            description = "(" + meterial[i].Possession.ToString() + "/" + meterialItem_quantity[i].ToString() + ")" + meterial[i].Name;
            meterialItem_description.text = description;
        }
    }
    //点击创建后的事件
    public bool isAllow()
    {
        int isAllowCount = 0;
        for(int i =0;i<meterial.Count;i++)
        {
            if (meterial[i].Possession >= meterialItem_quantity[i])
            {
                isAllowCount++;
            }
        }
        Debug.Log(isAllowCount);
        Debug.Log(meterial.Count);
        if(isAllowCount == meterial.Count && BackpackManager.Instance.getOccpy()<30)
        {
            return true;
        }
        return false;
    }
    public void ConfirmEvents(int quantity)
    {
        string description;
        goods_number += quantity;
        goods_Possession.text = "拥有: " + goods_number;
        for (int i = 0;i<meterial.Count;i++)
        {
            meterialItem_description = Demand.GetChild(i).GetChild(0).GetComponent<Text>();

            BackpackManager.Instance.UpdateMeterial(meterial[i],meterialItem_quantity[i]);
            BackpackManager.Instance.ForgingToBackpack(goods_Name.text, quantity);

            meterial[i].Possession = meterial[i].Possession - meterialItem_quantity[i];

            description = "(" + meterial[i].Possession.ToString() + "/" + meterialItem_quantity[i].ToString() + ")" + meterial[i].Name;
            meterialItem_description.text = description;
        }
    }
}
