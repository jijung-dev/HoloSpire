using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HoloSpire.HoloSpireCode.Relics;

public sealed class DoubleTroubleMarine : RelicMarine
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    // public override async Task AfterGoldGainedFromBounty(PlayerChoiceContext choiceContext, Creature? bountySource, int amount)
    // {
    //     await PlayerCmd.GainGold(amount, Owner);
    // }
}