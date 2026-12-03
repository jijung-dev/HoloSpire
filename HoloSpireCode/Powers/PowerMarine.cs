using BaseLib.Abstracts;
using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Extensions;
using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Powers;

/// <summary>
/// This is the base class for your mod's powers, which is set up to load the power's images from your mod's resources.
/// When creating a power, right click the Powers folder and create a new file with the Custom Power template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
/// </summary>
public abstract class PowerMarine : CustomPowerModel, IHookListenerMarine
{
    //Loads from HoloSpire/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    /// <summary>
    /// Whether this power is a buff or debuff.
    /// </summary>
    public abstract override PowerType Type { get; }

    /// <summary>
    /// How this power stacks if reapplied. Counter is the most common type, where applying the power again just
    /// adds to the amount. Single means the power does not stack, like Barricade. None functions identically to
    /// Single, but you're suggested to use Single as it is more explicit about how it will work.
    /// </summary>
    public abstract override PowerStackType StackType { get; }

    public virtual Task AfterCoinGained(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        return Task.CompletedTask;
    }

    public virtual Task AfterCoinModified(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        return Task.CompletedTask;
    }

    public virtual Task AfterCoinSpent(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        return Task.CompletedTask;
    }
    public virtual Task AfterGoldGainedFromBounty(PlayerChoiceContext choiceContext, Player owner, Creature? bountySource, int amount)
    {
        return Task.CompletedTask;
    }
}