using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    public List<InventoryItem> ownedItems = new List<InventoryItem>();
    public static event Action OnInventoryChange; 

    public void Awake(){
        if(instance == null){
            instance = this;
            DontDestroyOnLoad(gameObject);
        }else{
            Destroy(gameObject);
        }
    }
   
   public void AddReward(SlotReward reward){
        InventoryItem item_exists = null;

        for(int i = 0; i < ownedItems.Count; i++){
            if(ownedItems[i].rewardData == reward){
                item_exists = ownedItems[i];
                break; // will stop looking once we find it 
            }
        }

        if(item_exists != null){
            item_exists.stackCount += 1;
        }else{
            InventoryItem newItem = new InventoryItem(reward);
            ownedItems.Add(newItem);
        }
        OnInventoryChange?.Invoke(); // will trigger an event, telling that it has changed 
   }
}
