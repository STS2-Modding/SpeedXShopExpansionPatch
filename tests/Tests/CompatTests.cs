using System.Reflection;
using static Installed;

// Do the things this patch reaches for still exist in the game and MOD DLLs installed now? A failure here usually
// means a MOD or the game was updated.
internal static class CompatTests
{
    public static IEnumerable<(string, Action)> Checks()
    {
        yield return ("installed game: what the patch uses", () =>
        {
            var sts2 = Load("sts2");
            Type(sts2, "MegaCrit.Sts2.Core.Nodes.CommonUi.NProceedButton");
            Type(sts2, "MegaCrit.Sts2.Core.Nodes.Rooms.NMerchantRoom");
            var blitz = Type(sts2, "MegaCrit.Sts2.Core.Nodes.Rooms.NBlitzMerchantRoom");
            if (!blitz.Name.Contains("MerchantRoom")) throw new Exception("SpeedXShopExpansionPatch matches on the name");
        });
        yield return ("installed MOD: SpeedX auto proceed", () =>
        {
            var patch = Type(Load("SpeedX"), "SpeedX.Scripts.Patches.AutoProceedButtonPatch");
            var first = Method(patch, "Postfix").GetParameters().FirstOrDefault()?.ParameterType.Name;
            if (first != "NProceedButton") throw new Exception($"Postfix takes {first}, not NProceedButton");
        });
        yield return ("installed MOD: ShopExpansion blitz merchant and services", () =>
        {
            var mod = Load("ShopExpansion");
            Member(Type(mod, "ShopExpansion.Events.BlitzMerchantEvent"), "Inventory");
            var services = Type(mod, "ShopExpansion.Services.ModServiceKind");
            // The training environment's vocabulary has SERVICE_1000..1011.
            int count = Enum.GetNames(services).Length;
            if (count != 12) throw new Exception($"{count} services, the v3 training vocabulary was made for 12");
        });
    }
}
