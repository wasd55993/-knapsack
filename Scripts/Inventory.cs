using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    //物品
    private GameObject goods;
    public int goods_ID = -1;
    private Image goods_Image;
    private Text goods_Possession;
    private Text goods_Name;

    //锻造信息
    public int Forging_count = 0;//可锻造物品数量
    //生成物体
    public GameObject itemReal;
    public GameObject itemForging;
    public bool isExist = false;
    public bool isForging = false;

    //背包添加
    public void Background_AddItem(Item item,int possession)
    {
        //背包物品添加
        if(isExist == false)
        {
            goods_ID = (int)item.ID;

            goods = GameObject.Instantiate(itemReal);
            goods.transform.SetParent(GameObject.Find("Background_Item_Inventory").transform, false);
            goods.transform.position = transform.position;
            
            GameObject Image = goods.transform.Find("Item_Image").gameObject;
            GameObject Possession = goods.transform.Find("Item_Possession").gameObject;
            GameObject Name = goods.transform.Find("Item_Name").gameObject;

            //读取照片
            string imagePath = item.Image.Replace("Assets/Resources/", "");
            goods_Image = Image.GetComponent<Image>();
            goods_Image.sprite = Resources.Load<Sprite>(imagePath);
            //读取名字
            goods_Name = Name.GetComponent<Text>();
            goods_Name.text = item.Name;
            //读取数量
            goods_Possession = Possession.GetComponent<Text>();
            goods_Possession.text = possession.ToString();

            isExist = true;
        }
    }
    public void Forging_Additem(Item item)
    {
        //锻造物品添加
        if (isForging == false)
        {
            if (item.Itemtype == "weapons" || item.Itemtype == "ammunition")
            {
                Forging_count++;

                goods_ID = (int)item.ID;

                goods = GameObject.Instantiate(itemForging);
                goods.transform.SetParent(GameObject.Find("Forging_Item_Inventory").transform, false);
                goods.transform.position = transform.position;

                GameObject Image = goods.transform.Find("Item_Image").gameObject;
                GameObject Name = goods.transform.Find("Item_Name").gameObject;

                //读取照片
                string imagePath = item.Image.Replace("Assets/Resources/", "");
                goods_Image = Image.GetComponent<Image>();
                goods_Image.sprite = Resources.Load<Sprite>(imagePath);
                //读取名字
                goods_Name = Name.GetComponent<Text>();
                goods_Name.text = item.Name;

                isForging = true;
            }
        }
    }
}
