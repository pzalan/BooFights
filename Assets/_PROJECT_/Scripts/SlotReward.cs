using UnityEngine;

[CreateAssetMenu(fileName = "NewSlotReward", menuName = "Slot Machine/Reward Asset")]
public class SlotReward : ScriptableObject
{
    public string rewardName; // a unique name for the reward
    public Sprite icon;
    public string statToModify; //ex: MaxHealth, MovementSpeed
    public float valuePerSpin; // ex: 1f, .5f
}
