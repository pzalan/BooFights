
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventoryItem 
{
    public SlotReward rewardData;
    public int stackCount; 

    public InventoryItem(SlotReward reward){
        rewardData = reward;
        stackCount = 1;
    }
    
}
