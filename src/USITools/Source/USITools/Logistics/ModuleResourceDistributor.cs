using KSP.Localization;
namespace USITools
{
    [KSPModule("#LOC_USI_Tools_Module_ResourceDistributor")]
    public class ModuleResourceDistributor : PartModule
    {
        [KSPField]
        public int ResourceDistributionRange = 2000;

        // Info about the module in the Editor part list
        public override string GetInfo()
        {
            return Localizer.Format("#LOC_USI_Tools_Info_ResourceDistributor") + "\n\n" +
                Localizer.Format("#LOC_USI_Tools_Info_Range") + ResourceDistributionRange + "m\n" +
                Localizer.Format("#LOC_USI_Tools_Info_ReqPilot");
        }
    }
}