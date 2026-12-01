using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Combat.History;

public class PiratesCoinGainedEntry : CombatHistoryEntry
{
    public int Amount { get; }
    public CardModel? CardSource { get; }

    public override string Description => $"{Actor.Player?.Character.Id.Entry ?? "Null Entry"} gained {Amount} Coin(s)";

    public PiratesCoinGainedEntry(Player player, int amount, int roundNumber, CombatSide currentSide, CombatHistory history, IEnumerable<Player> players) :
        base(player.Creature, roundNumber, currentSide, history, players)
    {
        Amount = amount;
    }
    public PiratesCoinGainedEntry(Player player, int amount, CardModel? cardSource, int roundNumber, CombatSide currentSide, CombatHistory history, IEnumerable<Player> players) :
        base(player.Creature, roundNumber, currentSide, history, players)
    {
        Amount = amount;
        CardSource = cardSource;
    }
}