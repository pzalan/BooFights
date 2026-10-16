
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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

    private void OnEnable(){
        ResetSlotMachineUI();
    }

    private void ResetSlotMachineUI(){
        if(pushButton != null){
            pushButton.interactable = true;
        }
        if(nextWaveButton != null){
            nextWaveButton.gameObject.SetActive(false);
        }

        if (reel1Image != null) reel1Image.sprite = null;
        if (reel2Image != null) reel2Image.sprite = null;
        if (reel3Image != null) reel3Image.sprite = null;
    }

    public void PushButton(){
        if(pushButton != null){
            pushButton.interactable = false;
        }

        slotMachineBack.SpinSlotMachine(out SlotReward r1, out SlotReward r2, out SlotReward r3);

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

    public void OnNextWaveButtonClicked(){
        Time.timeScale = 1f;

        if(enemyManager != null){
            enemyManager.StartNewWave();
        }

        pushButton.interactable = false;

        slotMachinePanel.SetActive(false);
    }
}
