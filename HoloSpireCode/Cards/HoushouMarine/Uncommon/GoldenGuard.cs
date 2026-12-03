using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class GoldenGuardMarine() : CardMarine(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self, 20)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(17, ValueProp.Move)];
    protected override void OnUpgradeMarine()
    {
        MarineCmd.UpgradeCostBy(-5);
        DynamicVars.Block.UpgradeValueBy(5);
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
}