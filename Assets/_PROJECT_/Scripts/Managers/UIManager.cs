
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class UIManager : MonoBehaviour
{

    [SerializeField] private GameObject inventoryBox;
    [SerializeField] private Transform inventoryContainer;

    private Dictionary<SlotReward, InventorySlotUI> spawnedInventoryItems = new Dictionary<SlotReward, InventorySlotUI>(); //will match data to the its box in inventory 

    private void OnEnable(){
        InventoryManager.OnInventoryChange += RefreshInventoryUI;
    }

    private void OnDisable(){
        InventoryManager.OnInventoryChange -= RefreshInventoryUI;
    }

    private void RefreshInventoryUI(){
        List<InventoryItem> itemsList = InventoryManager.instance.ownedItems;

        for(int i = 0; i < itemsList.Count; i++){
            InventoryItem item = itemsList[i];

            if(spawnedInventoryItems.ContainsKey(item.rewardData)){ // if we find an item in our inventory we update the count 
                spawnedInventoryItems[item.rewardData].UpdateStackCount(item.stackCount);
            }else{
                GameObject newInventoryItem = Instantiate(inventoryBox, inventoryContainer);
                InventorySlotUI inventoryUI = newInventoryItem.GetComponent<InventorySlotUI>();
                inventoryUI.InitializeSlot(item.rewardData, item.stackCount); // intialize the ui and stack count 
                spawnedInventoryItems.Add(item.rewardData, inventoryUI); //place a reference in the dict
            }
        }
    }
    public void PlayGame(){
        if(InventoryManager.instance != null){
            InventoryManager.instance.ResetInventory(); 
        }

        if(AudioManager.instance != null){
            AudioManager.instance.PlayBackgroundMusic();
        }
        SceneManager.LoadScene("FightArena");
    }

    public void RestartGame(){
        if(AudioManager.instance != null){
            AudioManager.instance.StopDeathClip();
        }

        Time.timeScale = 1f;
        if(InventoryManager.instance != null){
            InventoryManager.instance.ResetInventory();
        }
        SceneManager.LoadScene("Start");
    }

    public void Quit(){
        Application.Quit();
    }
}
