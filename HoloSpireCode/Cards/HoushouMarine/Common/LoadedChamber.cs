using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class LoadedChamberMarine() : CardMarine(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>(), HoverTipFactory.FromCard<CannonBallMarine>()];
    protected override void OnUpgradeMarine() => EnergyCost.UpgradeBy(-1);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await BulletMarine.CreateInHand(Owner, CombatState!);
        await PowerCmd.Apply<CannonBallNextTurnPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }
}