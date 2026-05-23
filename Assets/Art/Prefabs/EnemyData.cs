using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Battle/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHP = 50;
    public int attack = 10;
    public int goldReward = 10;
}