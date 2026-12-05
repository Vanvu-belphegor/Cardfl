
using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.CorgiEngine;

public class ManaBarUI : MonoBehaviour,
    MMEventListener<CorgiEngineEvent>
{
    [SerializeField] private MMProgressBar manaBar;

    private ManaSystem mana;

    private void OnEnable()
    {
        this.MMEventStartListening<CorgiEngineEvent>();

        if (LevelManager.HasInstance &&
            LevelManager.Instance.Players != null &&
            LevelManager.Instance.Players.Count > 0)
        {
            Bind(LevelManager.Instance.Players[0]);
        }
    }

    private void OnDisable()
    {
        this.MMEventStopListening<CorgiEngineEvent>();

        if (mana != null)
            mana.OnManaChanged -= Refresh;

        mana = null;
    }

    public void OnMMEvent(CorgiEngineEvent e)
    {
        if (e.EventType == CorgiEngineEventTypes.LevelStart ||
            e.EventType == CorgiEngineEventTypes.Respawn)
        {
            Bind(e.OriginCharacter);
        }
    }

    private void Bind(Character player)
    {
        if (mana != null)
            mana.OnManaChanged -= Refresh;

        mana = player != null
            ? player.GetComponent<ManaSystem>()
            : null;

        if (mana == null)
            return;

        mana.OnManaChanged += Refresh;

        Refresh(mana.CurrentMana, mana.MaxMana);
    }

    private void Refresh(int current, int maximum)
    {
        if (manaBar == null)
            return;

        manaBar.TextValueMultiplier = maximum;
        manaBar.SetBar(current, 0, maximum);
    }
}
