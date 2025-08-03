using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemOnClick : MonoBehaviour
{
    //判断物品在背包还是锻造页面
    private GameObject itemParent;
    //选中框对象
    GameObject go;
    //锻造表
    public GameObject foc;
    //锻造物品ID
    private string item_Name;
    private static GameObject currentlySelected;
    private void Start()
    {
        go = transform.Find("Item_Selected").gameObject;
        item_Name = transform.Find("Item_Name").GetComponent<Text>().text;
        itemParent = transform.parent.gameObject;
        go.SetActive(false);
    }
    public void onClick()
    {
        // 如果已有选中对象，先取消其选中状态
        if (currentlySelected != null && currentlySelected != go)
        {
            currentlySelected.SetActive(false);
        }

        // 设置当前对象为选中状态
        currentlySelected = go;
        go.SetActive(true);

        if(itemParent.name == "Forging_Item_Inventory")
        { 
            BackpackManager.Instance.AddForgingWatch(item_Name);
    
        }
    }
}
