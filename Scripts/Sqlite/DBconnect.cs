using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System;
using System.Runtime.CompilerServices;
using System.IO;

public class DBconnect
{
    public SqliteConnection _sqlConn;

    public DBconnect(string dbPath)
    {
        if(!File.Exists(dbPath))
        {
            CreateDBSqlite(dbPath);
        }
        connectDBSqlite(dbPath);
    }

   private bool CreateDBSqlite(string dbPath)
    {
        try
        {
            var dirName = new FileInfo(dbPath).Directory.FullName;
            if (!Directory.Exists(dirName))
            {
                Directory.CreateDirectory(new FileInfo(dbPath).Directory.FullName);
            }

            SqliteConnection.CreateFile(dbPath);
            return true;
        }catch (Exception e)
        {
            Debug.LogError(e.Message);
            return false;
        }
    }
    private bool connectDBSqlite(string dbPath)
    {
        try
        {
            _sqlConn = new SqliteConnection(new SqliteConnectionStringBuilder() { DataSource = dbPath}.ToString());
            _sqlConn.Open();
            return true;
        }catch(Exception e) 
        {
            Debug.LogError(e.Message);
            return false;
        }
    }
    public void Dispose()
    {
        _sqlConn.Dispose();
    }
}
