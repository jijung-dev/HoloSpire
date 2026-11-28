using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class BribeForSafetyMarine : CardMarine
{
    public BribeForSafetyMarine() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        CustomResources<PirateCoin>.SetCanonicalCost(this, 10);
    }
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];
    protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(3);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BlockNextTurnPower>(choiceContext, Owner.Creature, DynamicVars.Block.IntValue, Owner.Creature, this);
    }
}