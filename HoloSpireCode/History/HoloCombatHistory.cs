using HoloSpire.HoloSpireCode.Combat.History;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Players;

public static class HoloCombatHistory
{
    public static CombatHistory? History
    {
        get
        {
            if (!CombatManager.Instance.IsOverOrEnding)
            {
                return CombatManager.Instance.History;
            }
            return null;
        }
    }
    public static void PiratesCoinModified(ICombatState combatState, int amount, Player player)
    {
        History?.Add(combatState, new PiratesCoinModifiedEntry(player, amount, combatState.RoundNumber, combatState.CurrentSide, History, combatState.Players));
        if (amount > 0)
        {
            PiratesCoinGained(combatState, amount, player);
        }
        else
        {
            PiratesCoinSpent(combatState, -amount, player);
        }
    }
    public static void PiratesCoinSpent(ICombatState combatState, int amount, Player player)
    {
        History?.Add(combatState, new PiratesCoinSpentEntry(player, amount, combatState.RoundNumber, combatState.CurrentSide, History, combatState.Players));
    }
    public static void PiratesCoinGained(ICombatState combatState, int amount, Player player)
    {
        History?.Add(combatState, new PiratesCoinGainedEntry(player, amount, combatState.RoundNumber, combatState.CurrentSide, History, combatState.Players));
    }
}