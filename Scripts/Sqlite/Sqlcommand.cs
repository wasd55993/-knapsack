using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Text;
using Unity.VisualScripting;
using System.Reflection;
using System;
using System.Data;

public class Sqlcommand: DBconnect
{
    private SqliteCommand sqliteCommand;

    public Sqlcommand(string dbpath):base(dbpath)
    {
        sqliteCommand = _sqlConn.CreateCommand();
    }

    //建表
    public int CreateTable<T>()
    {
        var type = typeof(T);
        var tableName = type.Name;
        var sql = new StringBuilder();
        var property = type.GetProperties();

        sql.Append($"create table if not exists {tableName} (");
        foreach ( var p in property)
        {
            var attribute = p.GetCustomAttribute<ModleHelp>();
            if ( attribute.isCreate == true )
            { 
                sql.Append($" {p.Name} {p.PropertyType.Name } ");
                if(attribute.isPrimaryKey == true)
                {
                    sql.Append("primary key ,");
                }
                else { sql.Append(","); }
            }
        }
        sql.Remove(sql.Length - 1, 1);
        sql.Append(')');

        sqliteCommand.CommandText = sql.ToString();
        return sqliteCommand.ExecuteNonQuery();
    }
    //删表
    public int DeleteTable<T>()
    {
        var sql = $"Drop table {typeof(T).Name}";
        sqliteCommand.CommandText = sql;
        return sqliteCommand.ExecuteNonQuery();
    }
    //数据库数据量
    public int Datacount<T>()
    {
        var sql = $"select count(*) from {typeof(T).Name}";

        sqliteCommand.CommandText = sql;
        var count = Convert.ToInt32(sqliteCommand.ExecuteScalar());
        return count;
    }
    //插入数据
    public int Insertdata<T>(T t) where T : class
    {
        if(t == default(T))
        {
            Debug.Log("Insert参数错误");
            return -1;
        }
        var type = typeof(T);
        StringBuilder sql = new StringBuilder();
        var propertys = type.GetProperties();

        sql.Append($"insert or ignore into {type.Name} (");

        foreach( var p in propertys) 
        {
            if (p.GetCustomAttribute<ModleHelp>().isCreate == true)
            {
                sql.Append(p.GetCustomAttribute<ModleHelp>().FieldName);
                sql.Append(",");
            }
        }
        sql.Remove(sql.Length - 1, 1);
        sql.Append(") values (");
        foreach (var p in propertys)
        {
            if (p.GetCustomAttribute<ModleHelp>().isCreate == true)
            {
                if(p.GetCustomAttribute<ModleHelp>().Type == "string")
                {
                    sql.Append($"'{p.GetValue(t)}'");
                }else
                {
                    sql.Append(p.GetValue(t));
                }
                sql.Append(",");
            }
        }
        sql.Remove(sql.Length - 1, 1);
        sql.Append(")");

        sqliteCommand.CommandText = sql.ToString();
        return sqliteCommand.ExecuteNonQuery();
    }
    //删除数据
    public int Deletedata<T>(long id)
    {
        var sql = $"delete from {typeof(T).Name} where ID = {id}";
        sqliteCommand.CommandText = sql.ToString();
        return sqliteCommand.ExecuteNonQuery();
    }
    //更新背包物品数量
    public int Updatedata<T>(T t, long id, long currentPossession, long possession = 0)where T : class
    {
        if(t == default(T))
        {
            Debug.Log("Updatedata参数错误");
            return -1;
        }
        var type = typeof(T);
        StringBuilder sql = new StringBuilder();
        var propertys = type.GetProperties();

        sql.Append($"update {type.Name} set ");

        foreach( var p in propertys) 
        {
            if(p.GetCustomAttribute<ModleHelp>().isCreate
                && p.GetCustomAttribute<ModleHelp>().FieldName == "Possession")
            {
                sql.Append($"{p.GetCustomAttribute<ModleHelp>().FieldName} = ");
                sql.Append(currentPossession + possession);
            }
        }
        sql.Append($" where ID = {id}");

        Debug.Log(sql.ToString());

        sqliteCommand.CommandText = sql.ToString();
        return sqliteCommand.ExecuteNonQuery();
    }
    //获取背包物品信息
    //按ID查找
    public T selectByID<T>(long id)where T : class
    {
        var type = typeof(T);
        var sql = $"select * from {type.Name} where ID = {id}";
        sqliteCommand.CommandText = sql;
        var dr = sqliteCommand.ExecuteReader();

        if(dr!=null && dr.Read())
        {
            sqliteCommand.Dispose();
            return ReaderToData<T>(dr);
        }
        return default(T);
    }
    //按行查找
    public T SelectByRowNumber<T>(int rowNumber) where T : class
    {
        var type = typeof(T);
        // 使用LIMIT和OFFSET实现按行查询
        var sql = $"select * from {type.Name} limit 1 offset {rowNumber}";

        sqliteCommand.CommandText = sql;
        var dr = sqliteCommand.ExecuteReader();

        if (dr != null && dr.Read())
        {
            return ReaderToData<T>(dr);
        }
        return default(T);
    }
    public T ReaderToData<T>(SqliteDataReader dr) where T : class
    {
        try
        {
            List<string> FieldName = new List<string>();
            for(int i = 0;i<dr.FieldCount;i++)
            {
                FieldName.Add(dr.GetName(i));
            }
            var type = typeof(T);
            T data = Activator.CreateInstance<T>();
            var propertys = type.GetProperties();

            foreach( var p in propertys) 
            {
                if (!p.CanWrite) continue;
                var fileName = p.GetCustomAttribute<ModleHelp>().FieldName;
                if(FieldName.Contains(fileName) && p.GetCustomAttribute<ModleHelp>().isCreate)
                {
                    p.SetValue(data, dr[fileName]);
                }
            }

            return data;
        }
        catch( Exception ex ) 
        {
            Debug.LogError($"ReaderToData转换出错,类型{typeof(T).Name},错误消息{ex.Message}");
            return null;
        }
    }
}
