using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace ConstructionLoyaltyPenaltyRemover
{
    /// <summary>
    /// Entry point for the mod. Applies Harmony patches that remove low-loyalty
    /// construction penalties while preserving vanilla construction bonuses.
    /// </summary>
    public class SubModule : MBSubModuleBase
    {
        internal const string HarmonyId = "com.constructionloyaltypenaltyremover.bannerlord";

        private Harmony _harmony;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            _harmony = new Harmony(HarmonyId);
            _harmony.PatchAll();

            InformationManager.DisplayMessage(
                new InformationMessage("Construction Loyalty Penalty Remover: Loaded.", Colors.Green));
        }

        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();
            _harmony?.UnpatchAll(HarmonyId);
        }
    }
}
