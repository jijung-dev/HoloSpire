using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Players;

namespace HoloSpire.HoloSpireCode.Combat.History;

public class PiratesCoinModifiedEntry : CombatHistoryEntry
{
    public int Amount { get; }

    public override string Description => $"{base.Actor.Player.Character.Id.Entry} {((Amount < 0) ? "lost" : "gained")} {Amount} Coin(s)";

    public PiratesCoinModifiedEntry(Player player, int amount, int roundNumber, CombatSide currentSide, CombatHistory history, IEnumerable<Player> players) :
        base(player.Creature, roundNumber, currentSide, history, players)
    {
        Amount = amount;
    }
}