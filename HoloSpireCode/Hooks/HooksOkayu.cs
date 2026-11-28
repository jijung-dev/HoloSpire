using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

public static class HooksOkayu
{
    public static async Task OnCardMoguMogu(IRunState runState, ICombatState? combatState, PlayerChoiceContext choiceContext, CardModel card)
    {
        foreach (IHookListenerOkayu listener in runState.IterateHookListeners(combatState).OfType<IHookListenerOkayu>())
        {
            await listener.AfterCardMoguMogu(choiceContext, card);
        }
    }
}