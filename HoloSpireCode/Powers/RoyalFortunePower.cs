using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class RoyalFortunePower : PowerMarine
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("ReduceCount", 0), PirateCoin.CoinIconVar];

    public override async Task AfterCoinSpent(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        if (owner != Owner.Player) return;
        DynamicVars["ReduceCount"].UpgradeValueBy(amount);

        if (DynamicVars["ReduceCount"].IntValue >= 30)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, Amount, Owner, null);
            DynamicVars["ReduceCount"].UpgradeValueBy(-30);
        }
        Flash();
    }
}
