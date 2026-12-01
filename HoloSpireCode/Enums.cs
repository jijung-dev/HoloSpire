using BaseLib.Patches.Content;

using MegaCrit.Sts2.Core.Entities.Cards;

namespace HoloSpire.HoloSpireCode.Keywords;

public static class CardKeywordOkayu
{
    [CustomEnum]
    public static CardKeyword Food;
    [CustomEnum]
    public static CardKeyword Mogumogu;
    [CustomEnum]
    public static CardKeyword Charmed;
    [CustomEnum]
    public static CardKeyword Charming;
}
public static class CardKeywordMarine
{
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Sealed;
}