using UnityEngine;

public enum SkillTargetMode
{
    Self,
    NearestEnemy
}

[CreateAssetMenu(menuName = "Cardfl/Skill")]
public class SkillData : ScriptableObject
{
    public string skillId;
    public string displayName;
    public Sprite icon;

    public int tier = 1;
    public int manaCost = 1;
    public float range = 3f;

    public SkillTargetMode targetMode;

    public EffectData[] effects;
}