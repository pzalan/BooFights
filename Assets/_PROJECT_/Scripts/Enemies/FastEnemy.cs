using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastEnemy : Enemy
{
    public override void Initialize(Transform playerTarget, EnemyManager managerRef){
        base.Initialize(playerTarget, managerRef);
        Debug.Log("Fast Enemy has spawned");
    }
}