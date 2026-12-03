using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class BulletSpecialistMarine() : CardMarine(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BulletSpecialistPower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>()];
    protected override void OnUpgradeMarine() => DynamicVars.Power<BulletSpecialistPower>().UpgradeValueBy(1);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<BulletSpecialistPower>(choiceContext, Owner.Creature, DynamicVars.Power<BulletSpecialistPower>().BaseValue, Owner.Creature, this);
    }
}