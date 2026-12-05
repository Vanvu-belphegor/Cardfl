
using System;
using System.Collections.Generic;
using UnityEngine;

public class PreparedCardStorage : MonoBehaviour
{
    [SerializeField, Min(1)]
    private int capacity = 8;

    private readonly List<SkillData> cards =
        new List<SkillData>();

    public int Count => cards.Count;
    public int Capacity => capacity;
    public bool IsFull => Count >= capacity;

    public event Action OnCardsChanged;

    public SkillData GetCard(int index)
    {
        if (index < 0 || index >= Count)
            return null;

        return cards[index];
    }

    public bool TryAdd(SkillData card)
    {
        if (card == null || IsFull)
            return false;

        cards.Add(card);
        OnCardsChanged?.Invoke();

        return true;
    }

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
            return false;

        cards.RemoveAt(index);
        OnCardsChanged?.Invoke();

        return true;
    }

    public bool MoveCard(int from, int to)
    {
        if (from < 0 || from >= Count ||
            to < 0 || to >= Count)
            return false;

        if (from == to)
            return true;

        SkillData card = cards[from];

        cards.RemoveAt(from);
        cards.Insert(to, card);

        OnCardsChanged?.Invoke();

        return true;
    }

    public void Clear()
    {
        cards.Clear();
        OnCardsChanged?.Invoke();
    }

#if UNITY_EDITOR
    [SerializeField] private int testIndex;

    [ContextMenu("Test/Print Cards")]
    private void PrintCards()
    {
        for (int i = 0; i < Count; i++)
        {
            Debug.Log($"{i}: {cards[i].displayName}");
        }

        Debug.Log($"Total: {Count}/{Capacity}");
    }

    [ContextMenu("Test/Discard Card")]
    private void TestDiscard()
    {
        if (Application.isPlaying)
            RemoveAt(testIndex);
    }

    [ContextMenu("Test/Move Card Up")]
    private void TestMoveUp()
    {
        if (Application.isPlaying)
            MoveCard(testIndex, testIndex - 1);
    }

    [ContextMenu("Test/Clear Cards")]
    private void TestClear()
    {
        if (Application.isPlaying)
            Clear();
    }
#endif
}
