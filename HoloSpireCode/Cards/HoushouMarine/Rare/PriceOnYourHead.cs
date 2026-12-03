using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class PriceOnYourHeadMarine() : CardMarine(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PriceOnYourHeadPower>(1)];
    protected override void OnUpgradeMarine() => DynamicVars.Power<PriceOnYourHeadPower>().UpgradeValueBy(1);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<PriceOnYourHeadPower>(choiceContext, Owner.Creature, DynamicVars.Power<PriceOnYourHeadPower>().BaseValue, Owner.Creature, this);
    }
}