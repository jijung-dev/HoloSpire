using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class LoadTheCannonsMarine : CardMarine
{
    public LoadTheCannonsMarine() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        CustomResources<PirateCoin>.SetCanonicalCost(this, 20);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>(), HoverTipFactory.FromCard<CannonBallMarine>()];

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
        CustomResources<PirateCoin>.Cost(this)?.UpgradeCostBy(-5);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> bulletCards = [.. CardPile.GetCards(Owner, PileType.Hand).Where(card => card.GetType() == typeof(BulletMarine))];
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        foreach (var bullet in bulletCards)
        {
            CardPileAddResult? cardPileAddResult = await CardCmd.TransformTo<CannonBallMarine>(bullet);
            if (IsUpgraded && cardPileAddResult.HasValue)
            {
                CardCmd.Upgrade(cardPileAddResult.Value.cardAdded);
            }
        }
    }
}