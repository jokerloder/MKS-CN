using KSP.Localization;
namespace USITools
{
    public class USI_ConverterOptions : GameParameters.CustomParameterNode
    {
        [GameParameters.CustomParameterUI("#LOC_USI_Tools_Opt_EVARequired", toolTip = "#LOC_USI_Tools_Opt_EVARequiredTip", autoPersistance = true)]
        public bool ConverterSwapRequiresEVA = true;

        [GameParameters.CustomParameterUI("#LOC_USI_Tools_Opt_RepairRequired", toolTip = "#LOC_USI_Tools_Opt_RepairRequiredTip", autoPersistance = true)]
        public bool ConverterSwapRequiresRepairSkill = true;

        [GameParameters.CustomFloatParameterUI("#LOC_USI_Tools_Opt_CostMultiplier", toolTip = "#LOC_USI_Tools_Opt_CostMultiplierTip", autoPersistance = true, minValue = 0f, maxValue = 5f, stepCount = 10)]
        public float ConverterSwapCostMultiplier = 1f;

        public static bool ConverterSwapRequiresRepairSkillEnabled
        {
            get
            {
                var options = HighLogic.CurrentGame.Parameters.CustomParams<USI_ConverterOptions>();

                return options.ConverterSwapRequiresRepairSkill;
            }
        }

        public static bool ConverterSwapRequiresEVAEnabled
        {
            get
            {
                var options = HighLogic.CurrentGame.Parameters.CustomParams<USI_ConverterOptions>();

                return options.ConverterSwapRequiresEVA;
            }
        }

        public static float ConverterSwapCostMultiplierValue
        {
            get
            {
                var options = HighLogic.CurrentGame.Parameters.CustomParams<USI_ConverterOptions>();

                return options.ConverterSwapCostMultiplier;
            }
        }

        public override string Section
        {
            get
            {
                return "Kolonization";
            }
        }

        public override string DisplaySection
        {
            get
            {
                return "Kolonization";
            }
        }

        public override string Title
        {
            get
            {
                return Localizer.Format("#LOC_USI_Tools_Opt_PageTitle");
            }
        }

        public override int SectionOrder
        {
            get
            {
                return 1;
            }
        }

        public override void SetDifficultyPreset(GameParameters.Preset preset)
        {
            base.SetDifficultyPreset(preset);
        }

        public override GameParameters.GameMode GameMode
        {
            get
            {
                return GameParameters.GameMode.ANY;
            }
        }

        public override bool HasPresets
        {
            get
            {
                return false;
            }
        }
    }
}
