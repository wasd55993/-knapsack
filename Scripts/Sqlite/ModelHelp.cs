using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModleHelp : Attribute
{
    public Func<object, object> TypeConverter {get ; set ;}
    //是否创建字段
    public bool isCreate { get; set; }
    //数据库中的名称
    public string FieldName { get; set; }
    //数据类型
    public string Type { get; set; }
    //是否为主键
    public bool isPrimaryKey { get; set; }

    public ModleHelp(bool isCreate, string FieldName, string Type, bool isPrimaryKey)
    {
        this.isCreate = isCreate;
        this.FieldName = FieldName;
        this.Type = Type;
        this.isPrimaryKey = isPrimaryKey;
    }
}
