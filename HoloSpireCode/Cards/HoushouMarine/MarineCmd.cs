using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Entities.Players;

public static class MarineCmd
{
    public static async Task GainCoin(int amount, PlayerCombatState playerCombatState)
    {
        CustomResources<PirateCoin>.Get(playerCombatState).ModifyAmount(amount);
    }
}