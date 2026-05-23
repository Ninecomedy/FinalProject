using UnityEngine;

public static class SaveSystem
{
    public const int SlotCount = 3;

    public static bool Save(int slot, GameSaveData saveData)
    {
        if (!IsValidSlot(slot))
        {
            Debug.LogWarning("Invalid Save Slot: " + slot);
            return false;
        }

        if (saveData == null)
        {
            Debug.LogError("Save Failed: Save data is missing");
            return false;
        }

        PlayerPrefs.SetInt(GetKey(slot, "HP"), saveData.CurrentHP);
        PlayerPrefs.SetInt(GetKey(slot, "MAXHP"), saveData.MaxHP);
        PlayerPrefs.SetInt(GetKey(slot, "ATK"), saveData.Attack);
        PlayerPrefs.SetInt(GetKey(slot, "DEF"), saveData.Defense);
        PlayerPrefs.SetInt(GetKey(slot, "GOLD"), saveData.Gold);

        PlayerPrefs.SetFloat(GetKey(slot, "POS_X"), saveData.Position.x);
        PlayerPrefs.SetFloat(GetKey(slot, "POS_Y"), saveData.Position.y);
        PlayerPrefs.SetFloat(GetKey(slot, "POS_Z"), saveData.Position.z);

        PlayerPrefs.SetString(GetKey(slot, "UNLOCKED_SKILLS"), saveData.UnlockedSkillIds ?? string.Empty);
        PlayerPrefs.SetString(GetKey(slot, "EQUIPPED_SKILL"), saveData.EquippedSkillId ?? string.Empty);

        PlayerPrefs.Save();

        Debug.Log($"Saved Slot {slot} | HP:{saveData.CurrentHP}/{saveData.MaxHP} ATK:{saveData.Attack} DEF:{saveData.Defense} GOLD:{saveData.Gold} POS:{saveData.Position}");

        return true;
    }

    public static bool Load(int slot, out GameSaveData saveData)
    {
        saveData = null;

        if (!IsValidSlot(slot))
        {
            Debug.LogWarning("Invalid Load Slot: " + slot);
            return false;
        }

        if (!HasSave(slot))
        {
            Debug.LogWarning("Load Failed: Slot " + slot + " is empty");
            return false;
        }

        saveData = new GameSaveData
        {
            CurrentHP = PlayerPrefs.GetInt(GetKey(slot, "HP")),
            MaxHP = PlayerPrefs.GetInt(GetKey(slot, "MAXHP")),
            Attack = PlayerPrefs.GetInt(GetKey(slot, "ATK")),
            Defense = PlayerPrefs.GetInt(GetKey(slot, "DEF")),
            Gold = PlayerPrefs.GetInt(GetKey(slot, "GOLD")),
            Position = new Vector3(
                PlayerPrefs.GetFloat(GetKey(slot, "POS_X")),
                PlayerPrefs.GetFloat(GetKey(slot, "POS_Y")),
                PlayerPrefs.GetFloat(GetKey(slot, "POS_Z"))
            ),
            UnlockedSkillIds = PlayerPrefs.GetString(GetKey(slot, "UNLOCKED_SKILLS"), string.Empty),
            EquippedSkillId = PlayerPrefs.GetString(GetKey(slot, "EQUIPPED_SKILL"), string.Empty)
        };

        Debug.Log($"Loaded Slot {slot} | HP:{saveData.CurrentHP}/{saveData.MaxHP} ATK:{saveData.Attack} DEF:{saveData.Defense} GOLD:{saveData.Gold} POS:{saveData.Position}");

        return true;
    }

    public static bool HasSave(int slot)
    {
        return IsValidSlot(slot) && PlayerPrefs.HasKey(GetKey(slot, "HP"));
    }

    public static void ResetAllSaveData()
    {
        for (int slot = 1; slot <= SlotCount; slot++)
        {
            PlayerPrefs.DeleteKey(GetKey(slot, "HP"));
            PlayerPrefs.DeleteKey(GetKey(slot, "MAXHP"));
            PlayerPrefs.DeleteKey(GetKey(slot, "ATK"));
            PlayerPrefs.DeleteKey(GetKey(slot, "DEF"));
            PlayerPrefs.DeleteKey(GetKey(slot, "GOLD"));

            PlayerPrefs.DeleteKey(GetKey(slot, "POS_X"));
            PlayerPrefs.DeleteKey(GetKey(slot, "POS_Y"));
            PlayerPrefs.DeleteKey(GetKey(slot, "POS_Z"));

            PlayerPrefs.DeleteKey(GetKey(slot, "UNLOCKED_SKILLS"));
            PlayerPrefs.DeleteKey(GetKey(slot, "EQUIPPED_SKILL"));
        }

        PlayerPrefs.Save();
        Debug.Log("All save data has been reset");
    }

    private static bool IsValidSlot(int slot)
    {
        return slot >= 1 && slot <= SlotCount;
    }

    private static string GetKey(int slot, string stat)
    {
        return "Slot" + slot + "_" + stat;
    }
}
