using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    enum SceneState
    {
        backpack,
        forging
    }

    //初始化场景
    SceneState scenestate = SceneState.backpack;
    //背包页面和锻造页面
    public GameObject Backpack;
    public GameObject Forging;
    //物品栏显示
    public int backpack_inventory_Count;
    public int Forging_inventory_Count;
    public Transform Background_Item_Inventory;
    public Transform Forging_Item_Inventory;
    public Transform ForgingWatch;
    //加载
    public bool BackpackisLoad = false;
    public bool ForgingisLoad = false;
    public static GameManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        backpack_inventory_Count = BackpackManager.Instance.backpackInventory.Count;
        Forging_inventory_Count = BackpackManager.Instance.forgingInventory.Count;

        Backpack.SetActive(false);
        Forging.SetActive(false);
    }
    private void Update()
    {
        switch (scenestate)
        {
            case SceneState.backpack:
                Backpack_function();
                break;
            case SceneState.forging:
                Forging_function();
                break;
        }
    }

    //背包功能
    public void Backpack_function()
    {
        ForgingisLoad = false;

        Backpack.SetActive(true);
        Forging.SetActive(false);

        if (!BackpackisLoad)
        {
            DeleteCurrentItem();
            BackpackManager.Instance.ItemToBackground();
            BackpackisLoad = true;
        }
    }
    public void Forging_function()
    {
        BackpackisLoad = false;

        Backpack.SetActive(false);
        Forging.SetActive(true);

        if (!ForgingisLoad)
        {
            DeleteCurrentItem();
            BackpackManager.Instance.ItemToForing();
            ForgingisLoad = true;
        }
    }


    //清除已加载的Item,在功能函数中重新加载,重置背包格子占位情况
    public void DeleteCurrentItem()
    {
        foreach(Transform child in Background_Item_Inventory)
        {
            Destroy(child.gameObject);
        }
        foreach(Transform chlid in Forging_Item_Inventory)
        {
            Destroy(chlid.gameObject);
        }
        foreach(Transform chlid in ForgingWatch)
        {
            Destroy(chlid.gameObject);
        }
        for(int i =0;i< backpack_inventory_Count; i++)
        {
            BackpackManager.Instance.backpackInventory[i].GetComponent<Inventory>().isExist = false;
        }
        for(int i =0; i< Forging_inventory_Count; i++)
        {
            BackpackManager.Instance.forgingInventory[i].GetComponent<Inventory>().isForging = false;
        }
    }
    public void ToForging()
    {
        scenestate = SceneState.forging;
    }
    public void ToBackpack()
    {
        scenestate = SceneState.backpack;
    }
}
