using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

public static class HooksMarine
{
    public static async Task OnCoinModified(IRunState runState, ICombatState? combatState, PlayerChoiceContext choiceContext, CardModel? cardSource, int amount)
    {
        foreach (IHookListenerMarine listener in runState.IterateHookListeners(combatState).OfType<IHookListenerMarine>())
        {
            await listener.AfterCoinModified(choiceContext, cardSource, amount);
            if (amount > 0)
            {
                await listener.AfterCoinGained(choiceContext, cardSource, amount);
            }
            else
            {
                await listener.AfterCoinSpent(choiceContext, cardSource, -amount);
            }
        }
    }
    public static async Task OnGoldGainFromBounty(IRunState runState, ICombatState? combatState, PlayerChoiceContext choiceContext, Creature? bountySource, int amount)
    {
        foreach (IHookListenerMarine listener in runState.IterateHookListeners(combatState).OfType<IHookListenerMarine>())
        {
            await listener.AfterGoldGainedFromBounty(choiceContext, bountySource, amount);
        }
    }
}