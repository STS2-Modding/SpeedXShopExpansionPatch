using Godot;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

public static partial class Seat
{
    // SpeedX
    public static void StartSpeedX() => SpeedXShopExpansionPatch.Main.Apply();
    public static bool AutoProceeds(string screen)
    {
        Node holder = screen switch
        {
            "NMerchantRoom" => new NMerchantRoom(),
            "NBlitzMerchantRoom" => new NBlitzMerchantRoom(),
            _ => new NRewardsScreen()
        };
        var middle = new Node();
        var button = new NProceedButton();
        holder.AddChild(middle);
        middle.AddChild(button);
        int before = SpeedX.Scripts.Patches.AutoProceedButtonPatch.Scheduled;
        SpeedX.Scripts.Patches.AutoProceedButtonPatch.Postfix(button);
        return SpeedX.Scripts.Patches.AutoProceedButtonPatch.Scheduled > before;
    }
    private class NMerchantRoom : Node;
    private class NBlitzMerchantRoom : NMerchantRoom;
    private class NRewardsScreen : Node;
}
