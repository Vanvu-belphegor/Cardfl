
using UnityEngine;
using MoreMountains.CorgiEngine;

[RequireComponent(typeof(ManaSystem))]
[RequireComponent(typeof(PreparedCardStorage))]
public class CardCrafting : MonoBehaviour
{
    [SerializeField]
    private SkillData[] availableCards;

    private ManaSystem mana;
    private PreparedCardStorage storage;
    private Health health;

    private bool isCreating;

    private void Awake()
    {
        mana = GetComponent<ManaSystem>();
        storage = GetComponent<PreparedCardStorage>();
        health = GetComponent<Health>();
    }

    public bool TryCreate(int index)
    {
        if (availableCards == null ||
            index < 0 ||
            index >= availableCards.Length)
            return false;

        return TryCreate(availableCards[index]);
    }

    public bool TryCreate(SkillData card)
    {
        if (isCreating || card == null ||
            mana == null || storage == null ||
            storage.IsFull)
            return false;

        if (health == null || health.CurrentHealth <= 0)
            return false;

        if (card.effects == null ||
            card.effects.Length == 0)
            return false;

        foreach (var effect in card.effects)
        {
            if (effect == null)
                return false;
        }

        if (!mana.CanSpend(card.manaCost))
            return false;

        isCreating = true;

        try
        {
            if (!mana.TrySpend(card.manaCost))
                return false;

            if (!storage.TryAdd(card))
            {
                mana.RestoreMana(card.manaCost);
                return false;
            }

            return true;
        }
        finally
        {
            isCreating = false;
        }
    }

#if UNITY_EDITOR
    [SerializeField] private int testRecipeIndex;

    [ContextMenu("Test/Create Card")]
    private void TestCreate()
    {
        if (!Application.isPlaying)
            return;

        Debug.Log(
            TryCreate(testRecipeIndex)
                ? "Created card"
                : "Cannot create card"
        );
    }
#endif
}
