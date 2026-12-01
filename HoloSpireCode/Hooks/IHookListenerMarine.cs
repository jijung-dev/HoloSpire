using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

public interface IHookListenerMarine
{
    public Task AfterCoinModified(PlayerChoiceContext choiceContext, CardModel? cardSource, int amount);
    public Task AfterCoinSpent(PlayerChoiceContext choiceContext, CardModel? cardSource, int amount);
    public Task AfterCoinGained(PlayerChoiceContext choiceContext, CardModel? cardSource, int amount);
    public Task AfterGoldGainedFromBounty(PlayerChoiceContext choiceContext, Creature? bountySource, int amount);
}