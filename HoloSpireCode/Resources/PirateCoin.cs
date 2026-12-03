using BaseLib.Abstracts;

using Godot;

using HoloSpire.HoloSpireCode.Character;
using HoloSpire.HoloSpireCode.Extensions;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Resources;

public partial class PirateCoin : BasicCustomResource
{
    public PirateCoin() : base("HoloSpire:PirateCoin")
    {
    }

    public static string CoinIconPath => "test.png".CharacterResourcesPath();
    public static string CoinIconSmolPath => "test_smol.png".CharacterResourcesPath();
    public override string TexturePath => CoinIconPath;
    public override string? IconPath => CoinIconSmolPath;
    private static string PirateCoinIcon => $"[img]{CoinIconSmolPath}[/img]";
    public static StringVar CoinIconVar => new StringVar("pirateCoinIcon", PirateCoinIcon);

    public override UnplayableReason UnplayableReason => UnplayableReason.StarCostTooHigh;
    public override bool ShouldShowDisplay()
    {
        if (Owner?.Character is HoushouMarine) return true;
        return base.ShouldShowDisplay();
    }

    public override HoverTip? MakeTip()
    {
        LocString locString = new LocString("static_hover_tips", Id + ".title");
        LocString locString2 = new LocString("static_hover_tips", Id + ".description");
        if (IconPath != null && ResourceLoader.Exists(IconPath))
        {
            locString.Add("pirateCoinIcon", "[img]" + IconPath + "[/img]");
            locString2.Add("pirateCoinIcon", "[img]" + IconPath + "[/img]");
        }

        return new HoverTip(locString, locString2);
    }
}


