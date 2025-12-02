using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using JetBrains.Annotations;
using OpenCover.Framework.Model;
using UnityEngine;

public class DataSaveMgr
{
    private static DataSaveMgr _instance = new();

    public static DataSaveMgr Instance
    {
        get { return _instance; }
    }

    private DataSaveMgr()
    { }

    /// <summary>
    /// PlayerPrefs保存自定义类型时使用该方法
    /// </summary>
    /// <param name="data">自定义类数据</param>
    /// <param name="keyString">数据唯一性标识符</param>
    public void SaveData(object data, string keyString)
    {
        if (data == null)
        {
            Debug.Log("请不要传入空值");
            return;
        }
        else if (keyString == null || keyString == "")
        {
            Debug.Log(data.ToString() + "请不要传入空的keyString");
            return;
        }
        else if (IsPrimitive(data))
        {
            Debug.Log(data.ToString() + "请不要传入基础类型数据，请使用SaveValue方法");
            return;
        }

        Type dataType = data.GetType();
        FieldInfo[] fieldsInfo = dataType.GetFields();
        string saveDataName;
        object fieldValue;
        foreach (FieldInfo fi in fieldsInfo)
        {
            //存储格式为： keyString_dataType_fieldType_fieldName
            saveDataName = keyString + "_" + dataType.Name + "_" + fi.FieldType.Name + "_" + fi.Name;
            fieldValue = fi.GetValue(data);
            SaveValue(fieldValue, saveDataName);
        }
    }

    private bool IsPrimitive(object data)
    {
        Type dataType = data.GetType();
        return dataType == typeof(int) || dataType == typeof(float) || dataType == typeof(bool) || dataType == typeof(string);
    }
    private void SaveValue(object value, string saveDataName)
    {
        //此处考虑当字段类为null情况，通过为每个字段添加一个标志位来表示是否为null
        //只有类是引用类型，所以只有类数据才能进入null判断
        if (value == null)
        {
            PlayerPrefs.SetInt(saveDataName + "_isNull", 1); //1表示null
            return;
        }
        Type valueType = value.GetType();
        if (valueType == typeof(int))
        {
            PlayerPrefs.SetInt(saveDataName, (int)value);
        }
        else if (valueType == typeof(string))
        {
            PlayerPrefs.SetString(saveDataName, (string)value);
        }
        else if (valueType == typeof(float))
        {
            PlayerPrefs.SetFloat(saveDataName, (float)value);
        }
        else if (valueType == typeof(bool))
        {
            PlayerPrefs.SetInt(saveDataName, (bool)value ? 1 : 0);  //bool 1为true，0为false
        }
        else if (valueType.IsArray)  //Array数组类型则使用Array作为父类存储具体的数组
        {
            Array array = value as Array;
            int count = array.Length;
            PlayerPrefs.SetInt(saveDataName, count);
            for (int i = 0; i < count; i++)
            {
                SaveValue(array.GetValue(i), saveDataName + i);
            }
        }
        //List<T>类型的存储，通过List<T>父类型IList通过索引器直接获取Object类型的List值，然后通过SaveData存储对应基础类型即可
        else if (typeof(IList).IsAssignableFrom(valueType))
        {
            IList list = value as IList;
            PlayerPrefs.SetInt(saveDataName, list.Count);
            for (int i = 0; i < list.Count; i++)
            {
                SaveValue(list[i], saveDataName + i);
            }
        }
        else if (typeof(IDictionary).IsAssignableFrom(valueType))
        {
            IDictionary dict = value as IDictionary;
            PlayerPrefs.SetInt(saveDataName, dict.Count);
            int index = 0;
            foreach (object key in dict.Keys)
            {
                SaveValue(key, saveDataName + "_key_" + index);
                SaveValue(dict[key], saveDataName + "_value_" + index);
                index++;
            }
        }
        //我们除了以上简单类型，其他类型假设都为class或struct
        else
        {
            SaveData(value, saveDataName);
        }

    }

    public object LoadData(Type type, string keyString)
    {
        //通过反射Activator.CreateInstance并通过无参构造函数创建对象
        //通过type.GetFields获取所有字段信息
        //通过SetValue并根据存储规则获取对应字段存储的值并赋值


        object dataObject = Activator.CreateInstance(type);
        FieldInfo[] fileldsInfo = type.GetFields();
        string LoadDataName = "";
        foreach (var fi in fileldsInfo)
        {
            //loadDataName + "_" + dataType.Name + "_" + fi.FieldType.Name + "_" + fi.Name;
            LoadDataName = keyString + "_" + type.Name + "_" + fi.FieldType.Name + "_" + fi.Name;
            if (!fi.FieldType.IsValueType) //引用类型需要判断是否为null
            {
                int isNull = PlayerPrefs.GetInt(LoadDataName + "_isNull", 0);
                if (isNull == 1) //1表示null
                {
                    fi.SetValue(dataObject, null);
                    continue;
                }
            }
            fi.SetValue(dataObject, LoadValue(fi.FieldType, LoadDataName));
        }
        return dataObject;
    }

    private object LoadValue(Type fieldType, string loadDataName)
    {
        if (fieldType == typeof(int))
        {
            return PlayerPrefs.GetInt(loadDataName, 0);
        }
        else if (fieldType == typeof(string))
        {
            return PlayerPrefs.GetString(loadDataName, string.Empty);
        }
        else if (fieldType == typeof(float))
        {
            return PlayerPrefs.GetFloat(loadDataName, 0) as object;
        }
        else if (fieldType == typeof(bool))
        {
            return PlayerPrefs.GetInt(loadDataName, 0) == 1 ? true : false as object;
        }
        else if (fieldType.IsArray) //数组
        {
            Type elementType = fieldType.GetElementType(); //通过GetElementType获取基础类型type
            int count = PlayerPrefs.GetInt(loadDataName);
            Array array = Array.CreateInstance(elementType, count); //通过Array.CreateInstance创建实例
            object value;
            for (int i = 0; i < count; i++)
            {
                value = LoadValue(elementType, loadDataName + i);
                array.SetValue(value, i);  //通过SetValue设定值
            }
            return array;
        }
        //List<T>类型的存储，通过List<T>父类型IList通过索引器直接获取Object类型的List值，然后通过SaveData存储对应基础类型即可
        else if (typeof(IList).IsAssignableFrom(fieldType))
        {
            IList list = Activator.CreateInstance(fieldType) as IList;
            Type[] listArgs = fieldType.GetGenericArguments();
            int count = PlayerPrefs.GetInt(loadDataName, 0);
            for (int i = 0; i < count; i++)
            {
                list.Add(LoadValue(listArgs[0], loadDataName + i));
            }
            return list;
        }
        else if (typeof(IDictionary).IsAssignableFrom(fieldType))
        {
            IDictionary dict = Activator.CreateInstance(fieldType) as IDictionary;
            Type[] dictArgs = fieldType.GetGenericArguments();
            int count = PlayerPrefs.GetInt(loadDataName, 0);
            object key;
            object value;
            for (int i = 0; i < count; i++)
            {
                key = LoadValue(dictArgs[0], loadDataName + "_key_" + i);
                value = LoadValue(dictArgs[1], loadDataName + "_value_" + i);
                dict.Add(key, value);
            }
            return dict;
        }
        //我们除了以上简单类型，其他类型假设都为class或struct
        else
        {
            return LoadData(fieldType, loadDataName);
        }

    }
}
