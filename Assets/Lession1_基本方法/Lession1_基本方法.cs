using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lession1_基本方法 : MonoBehaviour
{
    #region 何为数据持久化
    //就是将游戏数据存到磁盘/硬盘里(存盘)，以及从硬盘里转移到内存里的过程 
    #endregion


    // Start is called before the first frame update
    void Start()
    {
        #region 存数据 
        //类似键值对
        //只能存三种类型 
        //键类型为string类型
        //值类型有三种 int float string   对应三种API

        //使用需要点出PlayerPref才能用API
        PlayerPrefs.SetInt("MyAge", 18);
        PlayerPrefs.SetFloat("MyHeight", 178.5f);
        PlayerPrefs.SetString("MyName", "简由由");
        //这里存储的参数是存储到内存里，还没有存到硬盘里;
        //当游戏结束时，会自动存储到硬盘里，但不正常退出如崩溃就会丢失信息;
        PlayerPrefs.Save();
        //调用该函数可以手动存储信息到硬盘里;

        //如果不同类型使用同一个键名，会进行覆盖，将后编辑的值覆盖之前的值;
        #endregion

        #region 读数据
        //在运行时set也可以在后面被读取
        //优先从内存读取数据
        PlayerPrefs.SetFloat("MyAge", 2.1f);
        int age = PlayerPrefs.GetInt("MyAge");
        print(age);
        //Set一个float类型的键值对但和int类型的键值对用相同的键  输出的结果为0
        //GET这个API又第二个参数，是默认值，当我们找不到键值对应的值，会调用第二个参数的默认值，
        //因为我们的键被SetFloat覆盖了，所以会使用默认值，这里默认值是0
        //对应的键有值，就不会使用默认值
        #endregion

        #region 判断键是否有对应的值
        if(PlayerPrefs.HasKey("MyAge"))
        {
            print("键MyAge有对应的值");
        }
        #endregion

        #region 删除数据
        //删除指定键值对
        PlayerPrefs.DeleteKey("MyAge");
        //删除所有存储的信息
        PlayerPrefs.DeleteAll(); 
        #endregion
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
