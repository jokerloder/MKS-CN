using System.Collections.Generic;
using KSP.Localization;

namespace USITools
{
    [KSPModule("#LOC_USI_Tools_Module_PowerCoupler")]
    public class ModulePowerCoupler : PartModule
    {
        [KSPField(guiActive = true, guiName = "#LOC_USI_Tools_Logistics_PowerCoupler")]
        public string gui_powerCoupler;

        public int numPowerSources { get; set; }

        public void Update()
        {
            if (!HighLogic.LoadedSceneIsFlight)
                return;

            //Surface only
            if (vessel == null || !vessel.LandedOrSplashed)
            {
                gui_powerCoupler = "Not landed!";
            }
            else if (numPowerSources > 0)
            {
                gui_powerCoupler = numPowerSources + " PDU" + (numPowerSources == 1 ? "" : "s");
            }
            else
            {
                gui_powerCoupler = "No PDUs in Range";
            }
        }

        // Info about the module in the Editor part list
        public override string GetInfo()
        {
            return Localizer.Format("#LOC_USI_Tools_Info_PowerCoupler") + "\n\n" +
                Localizer.Format("#LOC_USI_Tools_Info_ReqLanded");
        }
    }
}