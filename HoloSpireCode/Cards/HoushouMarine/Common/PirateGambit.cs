using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class PirateGambitMarine : CardMarine
{
    public PirateGambitMarine() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        CustomResources<PirateCoin>.SetCanonicalCost(this, 10);
    }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => this.DynamicVars.Energy.UpgradeValueBy(1);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }
}