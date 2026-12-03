using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class CannonballGraveyardMarine() : CardMarine(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CannonBallMarine>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1),];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgradeMarine()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> bulletCards = [.. CardPile.GetCards(Owner, PileType.Exhaust).Where(card => card is CannonBallMarine)];
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            var card = bulletCards[i];
            card.SetToFreeThisTurn();
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }
}