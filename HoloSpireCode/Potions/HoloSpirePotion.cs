using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using HoloSpire.HoloSpireCode.Character;
using HoloSpire.HoloSpireCode.Extensions;

namespace HoloSpire.HoloSpireCode.Potions;

[Pool(typeof(HoloSpirePotionPool))]
public abstract class HoloSpirePotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}