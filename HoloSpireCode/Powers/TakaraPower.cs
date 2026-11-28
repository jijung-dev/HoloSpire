using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class TakaraPower : HoloSpirePower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player == Owner.Player)
        {
            Flash();
            await MarineCmd.GainCoin(DynamicVars["Coin"].IntValue, Owner.Player.PlayerCombatState!);
            await PlayerCmd.GainStars(Amount, Owner.Player);
        }
    }
}
