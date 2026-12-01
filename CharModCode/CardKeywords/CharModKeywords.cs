using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Content;
using STS2RitsuLib.Keywords;

namespace CharMod.CharModCode.CardKeywords;

public static class CharModKeywords
{
    public static CardKeyword Enhance =>
        ModKeywordRegistry.GetCardKeyword(ModContentRegistry.GetQualifiedKeywordId(MainFile.ModId, "ENHANCE"));
}
