using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class GoldenAmmunitionMarine() : CardMarine(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<GoldenAmmunitionPower>(6)];

    protected override void OnUpgradeMarine()
    {
        DynamicVars.Power<GoldenAmmunitionPower>().UpgradeValueBy(2);
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<GoldenAmmunitionPower>(choiceContext, Owner.Creature, DynamicVars.Power<GoldenAmmunitionPower>().BaseValue, Owner.Creature, this);
    }
}