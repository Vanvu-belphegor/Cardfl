using UnityEngine;

public class ManaSystem : MonoBehaviour
{
    [SerializeField] private int maxMana = 10;
    [SerializeField] private int startMana = 5;
    [SerializeField] private int regenPerSecond = 1;
    [SerializeField] private int currentMana;

    private float regenTimer;

    public int CurrentMana => currentMana;
    public int MaxMana => maxMana;

    private void Awake()
    {
        currentMana = Mathf.Clamp(startMana, 0, maxMana);
    }

    private void Update()
    {
        if (currentMana >= maxMana)
        {
            regenTimer = 0f;
            return;
        }

        float dt = GameClock.Instance != null
            ? GameClock.Instance.DeltaTime
            : Time.deltaTime;

        regenTimer += dt;

        while (regenTimer >= 1f && currentMana < maxMana)
        {
            regenTimer -= 1f;

            currentMana = Mathf.Min(
                currentMana + regenPerSecond,
                maxMana
            );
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

        currentMana -= amount;
        return true;
    }
}