
using System;
using UnityEngine;

public class ManaSystem : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxMana = 10;
    [SerializeField, Min(0)] private int startMana = 5;
    [SerializeField, Min(0)] private int regenPerSecond = 1;
    [SerializeField] private int currentMana;

    private float regenTimer;

    public int CurrentMana => currentMana;
    public int MaxMana => maxMana;

    public event Action<int, int> OnManaChanged;

    private void Awake()
    {
        ResetMana();
    }

    private void Update()
    {
        if (currentMana >= maxMana)
        {
            regenTimer = 0f;
            return;
        }

        if (regenPerSecond <= 0)
            return;

        regenTimer += Time.deltaTime;

        while (regenTimer >= 1f && currentMana < maxMana)
        {
            regenTimer -= 1f;
            RestoreMana(regenPerSecond);
        }

        if (currentMana >= maxMana)
            regenTimer = 0f;
    }

    public bool CanSpend(int amount)
    {
        return amount >= 0 && currentMana >= amount;
    }

    public bool TrySpend(int amount)
    {
        if (!CanSpend(amount))
            return false;

        SetMana(currentMana - amount);
        return true;
    }

    public void RestoreMana(int amount)
    {
        if (amount > 0)
            SetMana(currentMana + amount);
    }

    public void RestoreFullMana()
    {
        regenTimer = 0f;
        SetMana(maxMana);
    }

    public void ResetMana()
    {
        regenTimer = 0f;
        SetMana(startMana);
    }

    public void SetMaxMana(int amount)
    {
        maxMana = Mathf.Max(1, amount);
        currentMana = Mathf.Clamp(currentMana, 0, maxMana);

        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    private void SetMana(int amount)
    {
        int value = Mathf.Clamp(amount, 0, maxMana);

        if (currentMana == value)
            return;

        currentMana = value;

        OnManaChanged?.Invoke(currentMana, maxMana);
    }
}
