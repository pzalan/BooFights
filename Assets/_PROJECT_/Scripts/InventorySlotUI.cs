using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image itemIconImage;
    [SerializeField] private TextMeshProUGUI stackCountText;

    public void InitializeSlot(SlotReward reward, int currentStackCount){
        itemIconImage.sprite = reward.icon;
        stackCountText.text = "x" + currentStackCount.ToString();
    }

    public void UpdateStackCount(int newStackCount){
        stackCountText.text = "x" + newStackCount.ToString();
    }
}
