using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lession2_数据存储位置 : MonoBehaviour
{
    #region PalyerPrefs数据存储在哪里
    //不同平台存储的位置不同

    //Windous
    //存储在
    //HKCU\Software\[公司名称]\[产品名称] 项下的注册表中
    //公司名称和产品名称在"project setting"里设置名称
    //查找过程
    //运行 reedit
    //找 HKEY_CURRENT_USER
    //找SOFTWARE
    //找Unity
    //找UnityEditor
    //公司名称
    //产品名称

    //Android
    // /data/date/包名/shared_prefs/pkg-name.xml 

    //IOS
    // /Library/preferences/[应用ID].plist
    #endregion

    #region Playerprefs数据具有唯一性
    //Key决定 不同的key决定不同的数据
    //同一个小木中，不同数据的key相同 会造成数据丢失
    //要保证数据不丢失要建立一个保证key唯一的规则
    #endregion
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
