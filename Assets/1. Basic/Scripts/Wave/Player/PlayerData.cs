using UnityEngine;


[CreateAssetMenu(fileName = "PlayerData", menuName = "Datas/PlayerData")]
public class PlayerData : ScriptableObject
{
    public float MaxHealth;

    public float MoveSpeed;
    public float DashSpeed;
    public float JumpSpeed;
    
    public float AttackPower;
    public float AttackSpeed;
}
