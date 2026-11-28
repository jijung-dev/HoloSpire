using HoloSpire.HoloSpireCode.Marine.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class BarrelsPower : HoloSpirePower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if ((cardPlay.Card is BulletMarine || cardPlay.Card is CannonBallMarine) && cardPlay.Card.Owner.Creature == Owner)
        {
            IReadOnlyList<Creature> hittableEnemies = CombatState.HittableEnemies;
            if (hittableEnemies.Count != 0)
            {
                Creature item = Owner.Player!.RunState.Rng.CombatTargets.NextItem(hittableEnemies)!;
                await CreatureCmd.Damage(choiceContext, item, Amount, ValueProp.Move | ValueProp.Unpowered, null, null, null);
            }
        }
    }
}
