using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class RoyalRumbleMarine() : CardMarine(4, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12, ValueProp.Move), new IntVar("ReduceCount", 0)];
    protected override void OnUpgradeMarine() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Attack", Owner.Character.AttackAnimDelay);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
    public override Task AfterCoinSpent(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        if (owner != Owner) return Task.CompletedTask;

        IntVar currentCount = (IntVar)DynamicVars["ReduceCount"];
        currentCount.UpgradeValueBy(amount);

        if (currentCount.IntValue >= 15)
        {
            EnergyCost.AddThisCombat(-1);
            currentCount.UpgradeValueBy(-15);
        }
        DynamicVars["ReduceCount"].BaseValue = currentCount.IntValue;
        return Task.CompletedTask;
    }
}