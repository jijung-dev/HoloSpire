using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class GrandFinaleMarine() : CardMarine(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>()];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3, ValueProp.Move),
        new CalculationBaseVar(0),
        new CalculationExtraVar(1),
        new CalculatedVar("CalculatedBullet").WithMultiplier((CardModel card, Creature? _) =>
            PileType.Hand.GetPile(card.Owner).Cards.Concat(PileType.Draw.GetPile(card.Owner).Cards).Concat(PileType.Discard.GetPile(card.Owner).Cards).Count(c => c is BulletMarine))
    ];
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> bullets =
        [
            .. PileType.Hand.GetPile(Owner).Cards,
            .. PileType.Draw.GetPile(Owner).Cards,
            .. PileType.Discard.GetPile(Owner).Cards
        ];

        bullets = bullets.Where(c => c is BulletMarine).ToList();

        int num = bullets.Count;

        foreach (var bullet in bullets)
        {
            await CardCmd.Exhaust(choiceContext, bullet);
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .WithHitCount(num)
            .Execute(choiceContext);
    }
}