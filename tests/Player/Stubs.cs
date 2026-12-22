using System.Runtime.CompilerServices;

namespace SpeedX.Scripts.Patches
{
    public static class AutoProceedButtonPatch
    {
        public static int Scheduled;
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Postfix(MegaCrit.Sts2.Core.Nodes.CommonUi.NProceedButton __instance) => Scheduled++;
    }
}
