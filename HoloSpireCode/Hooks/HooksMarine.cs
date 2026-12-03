using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

public static class HooksMarine
{
    public static async Task OnCoinModified(IRunState runState, ICombatState? combatState, PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        var listeners = runState.IterateHookListeners(combatState).OfType<IHookListenerMarine>().ToList();

        foreach (var listener in listeners)
        {
            await listener.AfterCoinModified(choiceContext, owner, cardSource, amount);

            if (amount > 0)
                await listener.AfterCoinGained(choiceContext, owner, cardSource, amount);
            else if (amount < 0)
                await listener.AfterCoinSpent(choiceContext, owner, cardSource, -amount);
        }
    }

    public static async Task OnGoldGainFromBounty(IRunState runState, ICombatState? combatState, PlayerChoiceContext choiceContext, Player owner, Creature? bountySource, int amount)
    {
        var listeners = runState.IterateHookListeners(combatState).OfType<IHookListenerMarine>().ToList();

        foreach (var listener in listeners)
        {
            await listener.AfterGoldGainedFromBounty(choiceContext, owner, bountySource, amount);
        }
    }
}