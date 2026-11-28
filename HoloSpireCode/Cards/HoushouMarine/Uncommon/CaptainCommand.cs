using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class CaptainCommandMarine : CardMarine
{
    public CaptainCommandMarine() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        CustomResources<PirateCoin>.SetCanonicalCost(this, 10);
    }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override void OnUpgrade() => CustomResources<PirateCoin>.Cost(this)?.UpgradeCostBy(-5);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CardPileCmd.Draw(choiceContext, 1, Owner);
        await PlayerCmd.GainEnergy(1, Owner);
    }
}