using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class DesperateBargainMarine() : CardMarine(2, CardType.Power, CardRarity.Rare, TargetType.Self, 20)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DesperateBargainPower>(1), new PowerVar<StrengthPower>(5)];
    protected override void OnUpgradeMarine() => DynamicVars.Power<StrengthPower>().UpgradeValueBy(-2);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, -DynamicVars.Power<StrengthPower>().BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<DesperateBargainPower>(choiceContext, Owner.Creature, DynamicVars.Power<DesperateBargainPower>().BaseValue, Owner.Creature, this);
    }
}