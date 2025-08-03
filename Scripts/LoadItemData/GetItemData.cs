using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;

public class GetItemData
{
    public List<string> data = new List<string>();

    public void GetItem(int n)
    {
        LoadItemData.LoadFile(Application.streamingAssetsPath + "/Item_data.csv", action=>
        {
            var row = action[n];
            for (int i = 0; i < row.Length; i++)
            {
                data.Add(row[i]);
            }
        });
    }
}
