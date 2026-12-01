using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class CoinNextTurnPower : PowerMarine
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars => [PirateCoin.CoinIconVar];

    public override async Task AfterEnergyReset(Player player)
    {
        if (player == base.Owner.Player)
        {
            await MarineCmd.CoinModify(new ThrowingPlayerChoiceContext(), player, Amount, null);
            await PowerCmd.Remove(this);
        }
    }
}
