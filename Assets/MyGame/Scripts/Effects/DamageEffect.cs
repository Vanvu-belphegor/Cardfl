
using UnityEngine;
using MoreMountains.CorgiEngine;

[CreateAssetMenu(menuName = "Cardfl/Effects/Damage")]
public class DamageEffect : EffectData
{
    [Min(0)] public float amount = 5f;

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

        Vector3 direction =
            (context.Target.transform.position -
             context.Caster.transform.position).normalized;

        health.Damage(
            amount,
            context.Caster,
            0.1f,
            0.5f,
            direction
        );
    }
}
