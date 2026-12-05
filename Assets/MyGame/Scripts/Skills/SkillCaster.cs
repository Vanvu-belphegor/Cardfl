using UnityEngine;
using MoreMountains.CorgiEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SkillCaster : MonoBehaviour
{
    [SerializeField] private ManaSystem mana;
    [SerializeField]
    private SkillData[] slots =
        new SkillData[6];

    [SerializeField] private LayerMask enemyMask;

    private void Awake()
    {
        if (mana == null)
            mana = GetComponent<ManaSystem>();
    }

    private void Update()
    {
        for (int i = 0; i < 6; i++)
        {
#if ENABLE_INPUT_SYSTEM
            var keyboard = Keyboard.current;

            if (keyboard != null &&
                keyboard[(Key)((int)Key.Digit1 + i)]
                .wasPressedThisFrame)
            {
                TryCast(i);
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(
                (KeyCode)((int)KeyCode.Alpha1 + i)))
            {
                TryCast(i);
            }
#endif
        }
    }

    public void TryCast(int index)
    {
        if (mana == null ||
            index < 0 || index >= slots.Length)
            return;

        if (GameClock.Instance != null &&
            GameClock.Instance.IsPaused)
            return;

        SkillData skill = slots[index];

        if (skill == null ||
            skill.effects == null ||
            skill.effects.Length == 0)
            return;

        GameObject target = ResolveTarget(skill);

        if (target == null)
            return;

        if (!mana.TrySpend(skill.manaCost))
            return;

        var context = new SkillContext
        {
            Caster = gameObject,
            Target = target
        };

        foreach (var effect in skill.effects)
        {
            if (effect != null)
                effect.Apply(context);
        }
    }

    private GameObject ResolveTarget(SkillData skill)
    {
        if (skill.targetMode == SkillTargetMode.Self)
            return gameObject;

        var hits = Physics2D.OverlapCircleAll(
            transform.position,
            skill.range,
            enemyMask
        );

        Health nearest = null;
        float minDistance = float.MaxValue;

        foreach (var hit in hits)
        {
            var health = hit.GetComponentInParent<Health>();

            if (health == null ||
                health.CurrentHealth <= 0)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                health.transform.position
            );

            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = health;
            }
        }

        return nearest != null
            ? nearest.gameObject
            : null;
    }
}