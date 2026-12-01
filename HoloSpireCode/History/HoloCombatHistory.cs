using HoloSpire.HoloSpireCode.Combat.History;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

public static class HoloCombatHistory
{
    private static CombatHistory? History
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
    public static void PiratesCoinModified(ICombatState combatState, int amount, Player player, CardModel? cardSource)
    {
        History?.Add(combatState, new PiratesCoinModifiedEntry(player, amount, cardSource, combatState.RoundNumber, combatState.CurrentSide, History, combatState.Players));
        if (amount > 0)
        {
            PiratesCoinGained(combatState, amount, player, cardSource);
        }
        else
        {
            PiratesCoinSpent(combatState, -amount, player, cardSource);
        }
    }
    public static void PiratesCoinSpent(ICombatState combatState, int amount, Player player, CardModel? cardSource)
    {
        History?.Add(combatState, new PiratesCoinSpentEntry(player, amount, cardSource, combatState.RoundNumber, combatState.CurrentSide, History, combatState.Players));
    }
    public static void PiratesCoinGained(ICombatState combatState, int amount, Player player, CardModel? cardSource)
    {
        History?.Add(combatState, new PiratesCoinGainedEntry(player, amount, cardSource, combatState.RoundNumber, combatState.CurrentSide, History, combatState.Players));
    }
}