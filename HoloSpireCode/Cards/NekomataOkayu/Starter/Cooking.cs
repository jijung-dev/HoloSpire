using HoloSpire.HoloSpireCode.Character;
using HoloSpire.HoloSpireCode.Keywords;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Okayu.Cards;

public class CookingOkayu() : CardOkayu(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        IEnumerable<CardModel> cards = CardFactory.GetDistinctForCombat(Owner, ModelDb.CardPool<CardPoolOkayu>().GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint), 2, Owner.RunState.Rng.CombatCardGeneration)
        .Where(r => r.Rarity == CardRarity.Common && r.Keywords.Contains(CardKeywordOkayu.Food));
        foreach (CardModel item in cards)
		{
			await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Hand, Owner);
		}
    }
}