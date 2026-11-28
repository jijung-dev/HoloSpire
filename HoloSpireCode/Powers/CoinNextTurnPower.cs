using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class CoinNextTurnPower : HoloSpirePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player == base.Owner.Player)
        {
            CustomResources<PirateCoin>.Get(player.PlayerCombatState!).ModifyAmount(Amount);
            await PowerCmd.Remove(this);
        }
    }
}
