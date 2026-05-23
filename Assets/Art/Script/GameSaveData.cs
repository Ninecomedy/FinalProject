using UnityEngine;

public class GameSaveData
{
    public int CurrentHP { get; set; }
    public int MaxHP { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Gold { get; set; }
    public Vector3 Position { get; set; }
    public string UnlockedSkillIds { get; set; }
    public string EquippedSkillId { get; set; }
}
