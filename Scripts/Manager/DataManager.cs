using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DataManager : MonoBehaviour
{
    public Item item;
    GetItemData itemData;
    //数据库变量
    string dbPath;
    Sqlcommand sql;
    public static DataManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        //连接数据库
        dbPath = Application.dataPath + "/../Save/BackPack.db";
        //配置表初始化
        item = new Item();
        itemData = new GetItemData();

        CreateTable();
        InsertToItemTable();
    }
    //建表
    public void CreateTable()
    {
        sql = new Sqlcommand(dbPath);
        sql.CreateTable<Item>();
        sql.Dispose();
    }
    //向数据库填入数据
    public void InsertToItemTable()
    {
        sql = new Sqlcommand(dbPath);
        for (int n = 0; n < 8; n++)
        {
            itemData.GetItem(n+1);
            for(int i = 0;i < itemData.data.Count;i+=7)
            {
                item.ID = int.Parse(itemData.data[i]);
                item.Name = itemData.data[i + 1];
                item.Description = itemData.data[i + 2];
                item.Maximum_stacking = int.Parse(itemData.data[i + 3]);
                item.Itemtype = itemData.data[i + 4];
                item.Image = itemData.data[i + 5];
                item.Material = itemData.data[i + 6];
                item.Possession = 1;
            }
            sql.Insertdata(item);
        }
        sql.Dispose();
    }
    public void SelectedById(long id)
    {
        sql = new Sqlcommand(dbPath);
        sql.selectByID<Item>(id);
        sql.Dispose();
    }
}
