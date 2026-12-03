using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class GoldenAmmunitionPower : PowerMarine
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars => [PirateCoin.CoinIconVar];

    public override async Task AfterCoinModified(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        if (owner != Owner.Player) return;
        IReadOnlyList<Creature> hittableEnemies = CombatState.HittableEnemies;
        if (hittableEnemies.Count != 0)
        {
            Creature item = Owner.Player!.RunState.Rng.CombatTargets.NextItem(hittableEnemies)!;
            await CreatureCmd.Damage(choiceContext, item, Amount, ValueProp.Move | ValueProp.Unpowered, null, null, null);
        }
    }
}
