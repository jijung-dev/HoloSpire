using HoloSpire.HoloSpireCode.Keywords;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class PurificationMarine() : CardMarine(3, CardType.Skill, CardRarity.Rare, TargetType.Self, 20)
{
    protected override bool IsPlayable => IsUpgraded;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeywordMarine.Sealed, CardKeyword.Exhaust];
    protected override void OnUpgradeMarine() => RemoveKeyword(CardKeywordMarine.Sealed);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        List<PowerModel> powerToRemove = new();
        foreach (var power in Owner.Creature.Powers)
        {
            if (power.Type == PowerType.Debuff)
                powerToRemove.Add(power);
        }
        foreach (var power in powerToRemove)
        {
            await PowerCmd.Remove(power);
        }
    }
}