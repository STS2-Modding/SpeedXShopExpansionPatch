using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace SpeedXShopExpansionPatch;

// SpeedX's "auto proceed" presses the proceed button of merchant screens too: ShopExpansion's blitz merchant closes
// back to the map before anything can be bought. Auto proceed is left alone everywhere else.
[ModInitializer(nameof(Apply))]
public static class Main
{
    public static void Apply()
    {
        var target = AccessTools.Method("SpeedX.Scripts.Patches.AutoProceedButtonPatch:Postfix");
        if (target == null) return;
        new Harmony("local.speedxshopexpansionpatch").Patch(target, prefix: new HarmonyMethod(typeof(Main), nameof(Allow)));
        GD.Print("[SpeedXShopExpansionPatch] auto proceed is off on merchant screens.");
    }

    // false: SpeedX does not schedule a press for this button
    private static bool Allow(NProceedButton __0)
    {
        for (Node? node = __0; node != null; node = node.GetParent())
            if (node.GetType().Name.Contains("MerchantRoom"))
                return false;
        return true;
    }
}
