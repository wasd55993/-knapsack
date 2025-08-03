using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class BackpackManager : MonoBehaviour
{
    //数据库变量
    private string dbPath;
    private Sqlcommand sql;
    //背包物品数量
    private int itemCount;
    //背包现有物品数量
    public static int occupy = 0;
    public Text Backpack;
    //获取背包格子位置
    public List<Transform> backpackInventory;
    public List<Transform> forgingInventory;
    //物品池
    private List<Item> items = new List<Item>();
    //读取背包数据
    public bool IsLoaded = false;

    //锻造表位置
    public GameObject focPoint;

    public static BackpackManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        dbPath = Application.dataPath + "/../Save/BackPack.db";
        InitializeDatabase();
        LoadItems();
    }
    
    
    //获取背包现有存储格子
    public int getOccpy()
    {
        return occupy;
    }
    //获取背包物品品种数量
    public void InitializeDatabase()
    {
        try
        {
            sql = new Sqlcommand(dbPath);
            itemCount = sql.Datacount<Item>();
            sql.Dispose();
        }
        catch (Exception ex)
        {
            Debug.LogError($"数据库初始化失败: {ex.Message}");
        }
    }
    //加载背包数据库并读取背包数据，将其存放入对象池中
    public void LoadItems()
    {
        sql = new Sqlcommand(dbPath);
        try
        {
            items.Clear();

            // 使用更安全的方式获取数据
            for (int i = 1; i <= itemCount; i++)
            {
                var item = sql.selectByID<Item>(i);
                if (item != null)
                {
                    items.Add(new Item
                    {
                        ID = item.ID,
                        Name = item.Name,
                        Description = item.Description,
                        Maximum_stacking = item.Maximum_stacking,
                        Itemtype = item.Itemtype,
                        Image = item.Image,
                        Material = item.Material,
                        Possession = item.Possession
                    });
                }
            }
            Debug.Log($"成功加载 {items.Count} 个物品");
            sql.Dispose();
        }
        catch (Exception ex)
        {
            Debug.LogError($"加载物品数据失败: {ex.Message}");
            IsLoaded = false;
        }
    }
    //背包数据库中的物品加载到格子中
    public void ItemToBackground()
    {
        
        if (!IsLoaded)
        {
            InitializeDatabase();
            LoadItems();
            occupy = 0;
        }
        for (int i = 0; i < items.Count; i++)
        {
            if (occupy >= backpackInventory.Count) { return; }
            //统计数量，堆叠处理
            int maxStaking = (int)items[i].Maximum_stacking;
            int possession = (int)items[i].Possession;

            int quantity_Divisible = possession / maxStaking;
            int quantity_NDivisible = possession % maxStaking;

            Debug.Log(items[i].Name + ":" + quantity_Divisible.ToString() + "," + quantity_NDivisible.ToString());

            for (int j = 0; j < backpackInventory.Count; j++)
            {
                if(possession != 0)
                {
                    if (backpackInventory[j].GetComponent<Inventory>().isExist == false
                        && quantity_Divisible != 0)
                    {
                        backpackInventory[j].GetComponent<Inventory>().Background_AddItem(items[i],maxStaking);
                        occupy++;
                        quantity_Divisible--;
                        possession -= maxStaking;
                    }
                    else if(backpackInventory[j].GetComponent<Inventory>().isExist == false
                        && quantity_NDivisible != 0)
                    {
                        occupy++;
                        backpackInventory[j].GetComponent<Inventory>().Background_AddItem(items[i], quantity_NDivisible);
                        possession -= quantity_NDivisible;
                    }
                }
            }
        }
        //显示背包和空位的比例 
        string backpackText = "背包("+occupy.ToString()+"/"+ backpackInventory.Count.ToString()+")";
        Backpack.text = backpackText;
    }
    //添加物品到可锻造栏
    public void ItemToForing()
    {
        
        for (int i = 0;i<items.Count;i++)
        {
            if (items[i].Itemtype == "weapons" || items[i].Itemtype == "ammunition")
            {
                for (int j = 0;j<forgingInventory.Count;j++) 
                {
                    if (forgingInventory[j].GetComponent<Inventory>().isForging == false)
                    {
                        forgingInventory[j].GetComponent<Inventory>().Forging_Additem(items[i]);
                        break;
                    }
                }
            }
        }
    }
    //添加锻造物品信息条件
    public void AddForgingWatch(string forgingItemName)
    {

        //存储材料数量
        List<Item> meterialList = new List<Item>();
        List<int> idList = new List<int>();
        List<int> numberList = new List<int>();

        for (int i = 0;i<items.Count;i++)
        {
            //分割材料信息
            if (items[i].Name == forgingItemName)
            {
                string[] s = items[i].Material.Split("/");
                foreach (string s2 in s)
                {
                    int id = int.Parse(s2.Split(':')[0]);
                    idList.Add(id);
                    int number = int.Parse(s2.Split(":")[1]);
                    numberList.Add(number);
                }
                //添加物品到锻造材料列表
                for(int n = 0;n<idList.Count;n++)
                {
                    foreach (Item item in items)
                    {
                        if(item.ID == idList[n])
                        {
                            meterialList.Add(item);
                        }
                    }
                }
                focPoint.GetComponent<Forging_Click_Events>().AddForgingWatchToScene(items[i], meterialList, numberList);
            }
        }
    }
    
    
    //锻造物品后添加入背包
    public void ForgingToBackpack(string forgingItemName,long possession)
    {
        sql = new Sqlcommand(dbPath);

        foreach(Item item in items)
        {
            if(item.Name == forgingItemName)
            {
                sql.Updatedata(item, item.ID,item.Possession, possession);
            }
        }
        sql.Dispose();
    }
    //更新材料信息
    //
    public void UpdateMeterial(Item meterial, long needpossession)
    {
        sql = new Sqlcommand(dbPath);

        sql.Updatedata(meterial, meterial.ID, meterial.Possession,-needpossession);

        sql.Dispose();
    }
}
