using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrawlerEnemy : Enemy
{
    public override void Initialize(Transform playerTarget, EnemyManager managerRef){
        base.Initialize(playerTarget, managerRef);
        Debug.Log("Brawler Enemy has spawned");
    }
}
