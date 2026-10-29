
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private float baseMaxHealth = 3f; 
    [SerializeField] private float baseMovementSpeed = 5;
    [SerializeField] private float baseFireRate = 0.2f;
    [SerializeField] private float baseDamage = 1f;
    [SerializeField] private int baseMaxAmmo = 30;

    private float bonusMaxHealth = 0f;  // these are for the bonus stats after the slot machine
    private float bonusMovementSpeed = 0f; 
    private float bonusFireRate = 0f; 
    private float bonusDamage = 0f;
    private int bonusMaxAmmo = 0;

    public float MaxHealth => baseMaxHealth + bonusMaxHealth;
    public float MovementSpeed => baseMovementSpeed + bonusMovementSpeed;
    public float Damage => baseDamage + bonusDamage;
    public int MaxAmmo => baseMaxAmmo + bonusMaxAmmo;
    public float FireRate => Mathf.Max(0.02f, baseFireRate - bonusFireRate); // limits fire rate so it never gets to 0 or less

    public void AddFlatBonus(string statName, float amount){
        switch(statName){
            case "MaxHealth":
                bonusMaxHealth += amount;
                break;
            case "MovementSpeed":
                bonusMovementSpeed += amount; 
                break;
            case "FireRate":
                bonusFireRate += amount;
                break;
            case "Damage":
                bonusDamage += amount; 
                break;
            case "MaxAmmo":
                bonusMaxAmmo += Mathf.RoundToInt(amount); // casting to int since we are getting a float
                break;
            default:
                Debug.Log("Stat named, doesn't exist");
                break;
        }
        Debug.Log($"Stat boosted, stats are Health: {MaxHealth}, Speed: {MovementSpeed}, FireRate: {FireRate}, Damage: {Damage}, Ammo: {MaxAmmo}.");
    }
}
