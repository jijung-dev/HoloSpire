using HoloSpire.HoloSpireCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class BountyExecutionMarine() : CardMarine(3, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BountyPower>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgradeMarine() => EnergyCost.UpgradeBy(-1);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int num = cardPlay.Target.IsAlive ? cardPlay.Target.GetPowerAmount<BountyPower>() : 0;
        if (num > 0)
        {
            await PowerCmd.Apply<BountyPower>(choiceContext, cardPlay.Target, num, Owner.Creature, this);
        }
        await BountyKill(GetExecutedCreatures(CombatState!.HittableEnemies));

    }
    private IReadOnlyList<Creature> GetExecutedCreatures(IReadOnlyList<Creature> creatures)
    {
        return creatures.Where((Creature c) => c.GetPowerAmount<BountyPower>() >= c.CurrentHp).ToList();
    }
    private async Task BountyKill(IReadOnlyList<Creature> creatures)
    {
        if (creatures.Count == 0)
        {
            return;
        }
        ICombatState combatState = creatures.First().CombatState!;
        foreach (Creature creature in creatures)
        {
            await CreatureCmd.Kill(creature);
        }
    }
}