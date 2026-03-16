using UnityEngine;

[CreateAssetMenu(menuName = "GameplaySettings/Car Settings")]
public class CarSettings : ScriptableObject
{
    [Header("Movement")]
    public float Speed = 15f;

    [Header("Combat")]
    public int MaxHp = 100;
    public int TurretDamage = 20;
    public float TurretFireRate = 0.2f;
    public float HeatPerShot = 0.1f;    
    public float CoolingRate = 0.2f;    
    public float MaxHeat = 1f;   
}
