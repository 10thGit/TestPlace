using UnityEngine;


[CreateAssetMenu(fileName = "EnemyData", menuName = "Datas/EnemyData")]
public class EnemyData : ScriptableObject
{
    public float MaxHealth;
    public float MoveSpeed;
    public float AttackPower;
    public float AttackSpeed;
}
