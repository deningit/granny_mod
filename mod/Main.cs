using HarmonyLib;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(SmartGrannyMod.Main), "SmartGrannyMod", "0.1.0", "denin")]

namespace SmartGrannyMod
{
    public class Main : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("SmartGrannyMod loaded.");
        }
    }

    [HarmonyPatch(typeof(EnemyAIGranny), nameof(EnemyAIGranny.GrannyDecisions))]
    public static class GrannyDecisionsPatch
    {
        public static void Prefix(EnemyAIGranny __instance)
        {
            MelonLogger.Msg($"GrannyDecisions | pos: {__instance.transform.position}");
        }
    }
}
