using HoloSpire.HoloSpireCode.Keywords;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

public static class OkayuCmd
{
    public static async Task MoguMogu(PlayerChoiceContext choiceContext, Player owner)
    {
        IEnumerable<CardModel> munchableCards = CardPile.GetCards(owner, PileType.Discard).Where(card => card.Keywords.Contains(CardKeywordOkayu.Food));

        CardModel? card = (await CardSelectCmd.FromSimpleGrid(choiceContext, munchableCards.ToList(), owner, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1))).FirstOrDefault();
        if (card == null) return;
        if (!CombatManager.Instance.IsOverOrEnding)
        {
            ICombatState? combatState = card.CombatState ?? card.Owner.Creature.CombatState;
            IRunState? runState = card.RunState ?? card.Owner.RunState;
            await CardPileCmd.Add(card, PileType.Exhaust, CardPilePosition.Bottom, null);
            //New history possible?
            //CombatManager.Instance.History.CardExhausted(combatState, card);
            await HooksOkayu.OnCardMoguMogu(runState, combatState, choiceContext, card);
        }
    }
}