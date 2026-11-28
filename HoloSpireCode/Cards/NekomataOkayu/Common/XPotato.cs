using HoloSpire.HoloSpireCode.Keywords;
using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Okayu.Cards;

public class XPotatoOkayu() : CardOkayu(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies), IHookListenerOkayu
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeywordOkayu.Food];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move), new DynamicVar("DamageFood", 8)];
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["DamageFood"].UpgradeValueBy(4);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }

    public async Task AfterCardMoguMogu(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (card != this) return;

        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), CombatState!.HittableEnemies, new DamageVar(DynamicVars["DamageFood"].IntValue, ValueProp.Move), Owner.Creature);
    }
}