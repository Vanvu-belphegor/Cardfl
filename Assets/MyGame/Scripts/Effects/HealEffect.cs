
using UnityEngine;
using MoreMountains.CorgiEngine;

[CreateAssetMenu(menuName = "Cardfl/Effects/Heal")]
public class HealEffect : EffectData
{
    [Min(0)] public float amount = 10f;

    public override void Apply(SkillContext context)
    {
        if (context == null ||
            context.Caster == null ||
            context.Target == null)
            return;

        Health health =
            context.Target.GetComponentInParent<Health>();

        if (health == null ||
            !health.isActiveAndEnabled ||
            health.CurrentHealth <= 0)
            return;

        health.GetHealth(amount, context.Caster);
    }
}
