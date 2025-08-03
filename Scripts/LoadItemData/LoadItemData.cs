using System.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;

public static class LoadItemData
{
    public static void LoadFile(string path, Action<List<String[]>> action)
    {
        if (!File.Exists(path)) 
        {
            Debug.Log("Not Found File");
            return;
        }

        //读取文件
        StreamReader sr = null;
        try
        {
            sr = File.OpenText(path);
            List<String[]> data = new List<String[]>();
            string buffer;
            while ((buffer = sr.ReadLine()) != null)
            {
                data.Add(buffer.Split(","));
            }

            sr.Close();
            sr.Dispose();
            action?.Invoke(data);
        }catch (Exception e) { Debug.Log(e.Message); }
    }
}
