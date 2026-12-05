using UnityEngine;
using MoreMountains.CorgiEngine;

[CreateAssetMenu(menuName = "Cardfl/Effects/Damage")]
public class DamageEffect : EffectData
{
    public float amount = 5f;

    public override void Apply(SkillContext context)
    {
        var health = context.Target.GetComponent<Health>();

        if (health == null)
            return;

        health.Damage(
            amount,
            context.Caster,
            0.1f,
            0.5f,
            Vector3.zero
        );
    }
}