
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotMachine : MonoBehaviour
{   

    [SerializeField] private List<SlotReward> statBoostPool; // will be for the 70 or 25 percent stat boosts 
    [SerializeField] private List<SlotReward> itemPool; // will be the jackpot items

    [SerializeField] private PlayerStats playerStats;

    public float baseJackpotChance = 5f; // 3 Matches 
    public float basePairChance = 25f; // 2 Matches 
    public float baseConsolationChance = 70f; // 1 Match

    [SerializeField] private float luckIncreasePerSpin = 1.5f;

    private int totalSpins = 0;
    private int spinsSinceLastJackpot = 0;
    
    public void SpinSlotMachine(out SlotReward reel1, out SlotReward reel2, out SlotReward reel3){
        totalSpins++;

        var odds = GetOdds();

        float roll = Random.Range(0f, 100f);

        if(roll < odds.jackpot){

            spinsSinceLastJackpot = 0; // reset the luck, and give the Item to player 
            SlotReward prize = GetRandomFromPool(itemPool);

            reel1 = reel2 = reel3 = prize; //the slot machine will show same item
            GiveReward(prize);
        }else if(roll < (odds.pair + odds.jackpot)){

            spinsSinceLastJackpot++; // if they get 2 to match then wull receive 2 boosts
            SlotReward stat1 = GetRandomFromPool(statBoostPool);
            SlotReward stat2 = GetRandomFromPool(statBoostPool);

            reel1 = stat1;
            reel2 = stat1;
            reel3 = stat2;

            GiveReward(stat1);
            GiveReward(stat2);
        }else{
            spinsSinceLastJackpot++; // if no jackpot or 2 match just get 1 stat   
            SlotReward stat = GetRandomFromPool(statBoostPool);

            reel1 = stat;
            reel2 = GetDifferentStat(stat, statBoostPool);
            reel3 = GetDifferentStat(stat,statBoostPool, reel2);

            GiveReward(stat);
        }
    }

    private SlotReward GetRandomFromPool(List<SlotReward> pool){ // will get random stat from the list of stats 
        if(pool == null || pool.Count == 0){
            return null;
        }

        return pool[Random.Range(0, pool.Count)];
    }

    private SlotReward GetDifferentStat(SlotReward exclude1, List<SlotReward> pool, SlotReward exclude2 = null){ // when there's no match this will be called 

        List<SlotReward> validOptions = pool.FindAll(r => r != exclude1 && r !=exclude2); // makes a new list with stats that we don't want again 
        if(validOptions.Count > 0){
            return validOptions[Random.Range(0, validOptions.Count)];} // then returns a different stat to show in the slot machine 

        return pool[Random.Range(0, pool.Count)];
    }

    private void GiveReward(SlotReward reward){ // will modify the player stats and add the new stat boost given 
        if(reward == null) return;

        playerStats.AddFlatBonus(reward.statToModify, reward.valuePerSpin);

        if (InventoryManager.instance != null)
        {
            InventoryManager.instance.AddReward(reward);
        }else
        {
            Debug.LogError("SlotMachine: Could not find InventoryManager instance!");
        }

        SlotMachinceManager managerUI = FindAnyObjectByType<SlotMachinceManager>();
        if(managerUI != null){
            managerUI.LogEarnedReward(reward);
        }
        Debug.Log($" Stats rewarded: {reward.rewardName} Value: {reward.valuePerSpin} to {reward.statToModify}");
    }

    public (float jackpot, float pair, float consolation) GetOdds(){
        float currentJackpotChance = baseJackpotChance + (spinsSinceLastJackpot * luckIncreasePerSpin); // pity system
        currentJackpotChance = Mathf.Clamp(currentJackpotChance, 0f, 90f); // capping it so it doesn't give it to player right away

        float remainingPercentage = 100f - currentJackpotChance; // Distribute the reamining percentage to the Pair and Consolation Chance
        float currentPairChance = remainingPercentage * (25f / 95f);
        float currentConsolationChance = 100f - (currentJackpotChance + currentPairChance);

        return(Mathf.Round(currentJackpotChance), Mathf.Round(currentPairChance), Mathf.Round(currentConsolationChance));
    }

}
