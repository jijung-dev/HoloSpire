using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

public interface IHookListenerMarine
{
    public Task AfterCoinModified(PlayerChoiceContext choiceContext, Player owner,  CardModel? cardSource, int amount);
    public Task AfterCoinSpent(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount);
    public Task AfterCoinGained(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount);
    public Task AfterGoldGainedFromBounty(PlayerChoiceContext choiceContext, Player owner, Creature? bountySource, int amount);
}