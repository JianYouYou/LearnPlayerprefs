using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player
{
    public int Age;
    public string Name;
    public float ATK;
    public float DEF;
    public string KeyName;
    public Player(string KeyName)
    {
        this.KeyName = KeyName;
    }

    public List<Item> ItemList = new List<Item>();

    public List<Player> Players = new List<Player>();

    public void Save()
    {
        PlayerPrefs.SetInt(KeyName + "_Age",Age);
        PlayerPrefs.SetString(KeyName + "_Name", Name);
        PlayerPrefs.SetFloat(KeyName + "_ATK", ATK);
        PlayerPrefs.SetFloat(KeyName + "_DEF", DEF);

        PlayerPrefs.SetInt("ItemNum",ItemList.Count);
        for(int i = 0;i<ItemList.Count;i++)
        {
            PlayerPrefs.SetInt(KeyName + "_ID" + i,ItemList[i].ID);
            PlayerPrefs.SetInt(KeyName + "_Num" + i, ItemList[i].Num);
        }

        PlayerPrefs.Save();
    } 
    public void Load()
    {
        Age = PlayerPrefs.GetInt(KeyName + "_Age", 18);
        Name = PlayerPrefs.GetString(KeyName + "_Name", "未命名");
        ATK = PlayerPrefs.GetFloat(KeyName + "_ATK", 10);
        DEF = PlayerPrefs.GetFloat(KeyName + "_DEF", 5);

        Item item = new Item();
        for (int i = 0;i<ItemList.Count;i++)
        {
            item.ID = PlayerPrefs.GetInt(KeyName + "_ID" + i);
            item.Num = PlayerPrefs.GetInt(KeyName + "_Num" + i);
        }

    }



}
public class Item
{
    public int ID;
    public int Num;

}
public class test : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Player P = new Player("player1");
        Item item = new Item();
        item.ID = 1;
        item.Num = 1;
        P.ItemList.Add(item);
        for (int i = 0; i < P.ItemList.Count; i++)
        {
            print(P.ItemList[i].ID);
            print(P.ItemList[i].Num);
        }
        Player P2 = new Player("player2");
        P2.Name = "玩家2";
        P2.Age = 20;
        P2.DEF = 100;
        P2.Save();
        print(P2.Name);
        print(P2.Age);
        print(P2.DEF);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
