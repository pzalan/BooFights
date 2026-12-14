
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class SlotMachinceManager : MonoBehaviour
{
    [SerializeField] private Image reel1Image; // will be the reel display images
    [SerializeField] private Image reel2Image;
    [SerializeField] private Image reel3Image;
    
    [SerializeField] private List<Sprite> slotFlickeringPool; // will have a list of sprites to create the flickering 
    [SerializeField] private float spinDuration = 1.5f;

    [SerializeField] private SlotMachine slotMachineBack;
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private Button pushButton;
    [SerializeField] private Button nextWaveButton;

    [SerializeField] private GameObject slotMachinePanel;

    [SerializeField] private TextMeshProUGUI recapText;
    private List<string> rewardsEarnedThisSpin = new List<string>();

    [SerializeField] private GameObject slotReelsAndBackground; // this will be for the reels, so that the stat boost recap can appear
    [SerializeField] private TextMeshProUGUI statBoostOdds;

    private void OnEnable(){
        ResetSlotMachineUI();

        if(statBoostOdds != null){
            statBoostOdds.gameObject.SetActive(true);

            var odds =slotMachineBack.GetOdds();

            string statBoost_odds = $"     Odds:\n Jackpot: {odds.jackpot:0}%\n 2 Boosts: {odds.pair:0}%\n 1 Boost: {odds.consolation:0}%";

            statBoostOdds.text = statBoost_odds;
        }
    }

    private void ResetSlotMachineUI(){
        if(pushButton != null){
            pushButton.interactable = true;
        }

        if(slotReelsAndBackground != null){
        slotReelsAndBackground.SetActive(true);}

        if(nextWaveButton != null){
            nextWaveButton.gameObject.SetActive(false);
        }

        if (reel1Image != null) reel1Image.sprite = null;
        if (reel2Image != null) reel2Image.sprite = null;
        if (reel3Image != null) reel3Image.sprite = null;

        rewardsEarnedThisSpin.Clear();
        if(recapText != null) recapText.gameObject.SetActive(false);
    }

    public void LogEarnedReward(SlotReward reward){
        string recap_text = "   ITEM: " + reward.rewardName + " (+" + reward.valuePerSpin + " " + reward.statToModify + ")";
        rewardsEarnedThisSpin.Add(recap_text);
    }

    public void PushButton(){
        if(pushButton != null){
            pushButton.interactable = false;
        }

        rewardsEarnedThisSpin.Clear();

        slotMachineBack.SpinSlotMachine(out SlotReward r1, out SlotReward r2, out SlotReward r3);
        AudioManager.instance.PlaySlotMachineSpinClip();

        StartCoroutine(AnimateReels(r1, r2, r3));
    }

    private IEnumerator AnimateReels(SlotReward r1, SlotReward r2, SlotReward r3){
        float elasped = 0f; 
        float tickRate = 0.05f;

        while(elasped < spinDuration){
            if(slotFlickeringPool != null && slotFlickeringPool.Count > 0){
                reel1Image.sprite = slotFlickeringPool[Random.Range(0, slotFlickeringPool.Count)];
                reel2Image.sprite = slotFlickeringPool[Random.Range(0, slotFlickeringPool.Count)];
                reel3Image.sprite = slotFlickeringPool[Random.Range(0, slotFlickeringPool.Count)];
            }

            yield return new WaitForSecondsRealtime(tickRate);
            elasped += tickRate;
        }

        if(r1 != null) reel1Image.sprite = r1.icon; // will give the sprites to the reel image
        if(r2 != null) reel2Image.sprite = r2.icon;
        if(r3 != null) reel3Image.sprite = r3.icon;

        if(nextWaveButton != null) nextWaveButton.gameObject.SetActive(true); //reveals the button
    }

    public void OnNextWaveButtonClicked()
    {
        StartCoroutine(WaveStartCountdownRoutine());
    }


private IEnumerator WaveStartCountdownRoutine()
{
    if (slotReelsAndBackground != null) 
    {
        slotReelsAndBackground.SetActive(false);
    }

    if(statBoostOdds != null){
        statBoostOdds.gameObject.SetActive(false);
    }

    if(nextWaveButton != null){
        nextWaveButton.gameObject.SetActive(false);
    }

    if (recapText != null && rewardsEarnedThisSpin.Count > 0)
    {
        recapText.gameObject.SetActive(true);

        string fullMessage = "STAT BOOST RECAP    \n\n" + string.Join("\n", rewardsEarnedThisSpin);
        recapText.text = fullMessage;
    }

    yield return new WaitForSecondsRealtime(2.5f);

    if (recapText != null) 
    {
        recapText.gameObject.SetActive(false);
    }

    Time.timeScale = 1f;

    PlayerHealth playerHealth = FindAnyObjectByType<PlayerHealth>();
    if (playerHealth != null) 
    {
        playerHealth.ResetHealthToMax();
    }

    if (enemyManager != null) 
    {
        enemyManager.StartNewWave();
    }
    gameObject.SetActive(false);
}
}
