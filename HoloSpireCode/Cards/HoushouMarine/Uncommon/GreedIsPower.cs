using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class GreedIsPowerMarine() : CardMarine(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("CoinThreshold", 10),
        new CalculationBaseVar(2),
        new CalculationExtraVar(2),
        new CalculatedVar("CalculatedVigor").WithMultiplier((CardModel card, Creature? _) =>
        {
            if (!MarineCmd.TryGetCoinAmount(card.Owner.PlayerCombatState, out int? amount))
                return 0;

            decimal threshold = card.DynamicVars["CoinThreshold"].BaseValue;
            return Math.Floor((amount ?? 0) / threshold);
        })
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];

    protected override void OnUpgradeMarine()
    {
        EnergyCost.UpgradeBy(-1);
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, ((CalculatedVar)DynamicVars["CalculatedVigor"]).Calculate(Owner.Creature), Owner.Creature, this);
    }
}