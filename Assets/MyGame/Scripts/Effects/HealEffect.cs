using UnityEngine;
using MoreMountains.CorgiEngine;

[CreateAssetMenu(menuName = "Cardfl/Effects/Heal")]
public class HealEffect : EffectData
{
    public float amount = 10f;

    public override void Apply(SkillContext context)
    {
        var health = context.Target.GetComponent<Health>();

        if (health == null)
            return;

        health.GetHealth(amount, context.Caster);
    }
}