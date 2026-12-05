
using UnityEngine;
using MoreMountains.CorgiEngine;

[RequireComponent(typeof(PreparedCardStorage))]
public class SkillCaster : MonoBehaviour
{
    [SerializeField] private LayerMask enemyMask;

    [SerializeField, Min(0)]
    private float globalCooldown = 1f;

    private float cooldownRemaining;
    private bool isCasting;

    private Character character;
    private Health casterHealth;
    private PreparedCardStorage storage;

    public float GlobalCooldown => globalCooldown;
    public float CooldownRemaining => cooldownRemaining;
    public bool IsCasting => isCasting;

    public bool IsReady =>
        cooldownRemaining <= 0f && !isCasting;

    private void Awake()
    {
        character = GetComponent<Character>();
        casterHealth = GetComponent<Health>();
        storage = GetComponent<PreparedCardStorage>();
    }

    private void Update()
    {
        cooldownRemaining = Mathf.Max(
            0f,
            cooldownRemaining - Time.deltaTime
        );
    }

    public bool CanCast()
    {
        if (!isActiveAndEnabled ||
            !IsReady ||
            storage == null)
            return false;

        if (Time.timeScale <= 0f)
            return false;

        if (GameManager.HasInstance &&
            GameManager.Instance.Paused)
            return false;

        if (casterHealth == null ||
            casterHealth.CurrentHealth <= 0)
            return false;

        if (character == null ||
            character.ConditionState == null)
            return false;

        return character.ConditionState.CurrentState ==
            CharacterStates.CharacterConditions.Normal;
    }

    public bool TryCast(int index)
    {
        if (!CanCast())
            return false;

        SkillData skill = storage.GetCard(index);

        if (skill == null ||
            skill.effects == null ||
            skill.effects.Length == 0)
            return false;

        // Targeting se duoc bo sung o Phase 06.
        if (skill.requiresTargeting)
            return false;

        foreach (var effect in skill.effects)
        {
            if (effect == null)
                return false;
        }

        GameObject target = ResolveTarget(skill);

        if (target == null)
            return false;

        SkillContext context = new SkillContext
        {
            Caster = gameObject,
            Target = target
        };

        isCasting = true;

        try
        {
            if (!storage.RemoveAt(index))
                return false;

            cooldownRemaining = globalCooldown;

            foreach (var effect in skill.effects)
            {
                if (context.Target == null)
                    break;

                effect.Apply(context);
            }

            return true;
        }
        finally
        {
            isCasting = false;
        }
    }

    private GameObject ResolveTarget(SkillData skill)
    {
        if (skill.targetMode == SkillTargetMode.Self)
            return gameObject;

        if (skill.targetMode != SkillTargetMode.NearestEnemy)
            return null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            skill.range,
            enemyMask
        );

        Health nearest = null;
        float minDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            Health health =
                hit.GetComponentInParent<Health>();

            if (health == null ||
                health == casterHealth ||
                !health.isActiveAndEnabled ||
                health.CurrentHealth <= 0)
                continue;

            float distance =
                (health.transform.position -
                 transform.position).sqrMagnitude;

            if (distance < minDistance)
            {
                nearest = health;
                minDistance = distance;
            }
        }

        return nearest != null
            ? nearest.gameObject
            : null;
    }

    public void ResetCooldown()
    {
        cooldownRemaining = 0f;
    }

#if UNITY_EDITOR
    [SerializeField] private int testCardIndex;

    [ContextMenu("Test/Cast Card")]
    private void TestCast()
    {
        if (!Application.isPlaying)
            return;

        Debug.Log(
            TryCast(testCardIndex)
                ? "Card used"
                : "Cannot cast card"
        );
    }
#endif
}
