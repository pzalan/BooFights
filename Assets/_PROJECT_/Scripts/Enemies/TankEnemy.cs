using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankEnemy : Enemy
{
    public override void Initialize(Transform playerTarget, EnemyManager managerRef){
        base.Initialize(playerTarget, managerRef);
        Debug.Log("Tank has spawned");
    }
}