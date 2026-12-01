using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class CannonballGraveyardMarine() : CardMarine(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CannonBallMarine>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12, ValueProp.Move),
        new CalculationBaseVar(0),
        new CalculationExtraVar(1),
        new CalculatedVar("CalculatedCannonBall").WithMultiplier((CardModel card, Creature? _) => Enumerable.Count(PileType.Exhaust.GetPile(card.Owner).Cards, (CardModel c) => c is CannonBallMarine))
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int num = PileType.Exhaust.GetPile(Owner).Cards.Count((CardModel c) => c is CannonBallMarine);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitCount(num)
            .Execute(choiceContext);
    }
}