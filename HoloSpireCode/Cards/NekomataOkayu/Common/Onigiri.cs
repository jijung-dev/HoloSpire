using HoloSpire.HoloSpireCode.Keywords;
using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Okayu.Cards;

public class OnigiriOkayu() : CardOkayu(1, CardType.Skill, CardRarity.Common, TargetType.Self), IHookListenerOkayu
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeywordOkayu.Food];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];
    protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(3);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    public async Task AfterCardMoguMogu(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (card != this) return;

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, null);
    }
}