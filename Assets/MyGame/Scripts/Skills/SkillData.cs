
using UnityEngine;

public enum SkillTargetMode
{
    Self,
    NearestEnemy
}

[CreateAssetMenu(menuName = "Cardfl/Skill")]
public class SkillData : ScriptableObject
{
    [Header("Identity")]
    public string skillId;
    public string displayName;

    [TextArea]
    public string description;

    public Sprite icon;

    [Header("Crafting")]
    [Min(1)] public int tier = 1;
    [Min(0)] public int manaCost = 1;

    [Header("Targeting")]
    [Min(0)] public float range = 3f;

    public bool requiresTargeting;
    public SkillTargetMode targetMode;

    [Header("Effects")]
    public EffectData[] effects;
}
