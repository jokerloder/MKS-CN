using KSP.Localization;
namespace USITools
{
    [KSPModule("#LOC_USI_Tools_Module_USIWarehouse")]
    public class USI_ModuleResourceWarehouse : PartModule
    {
        [KSPField(guiName = "#LOC_USI_Tools_Logistics_PlanetaryWarehouse", guiActive = true, guiActiveEditor = true, isPersistant = true), UI_Toggle(disabledText = "#LOC_USI_Common_Off", enabledText = "#LOC_USI_Common_On")]
        public bool soiTransferEnabled = false;

        [KSPField(guiName = "#LOC_USI_Tools_Logistics_LocalWarehouse", guiActive = true, guiActiveEditor = true, isPersistant = true), UI_Toggle(disabledText = "#LOC_USI_Common_Off", enabledText = "#LOC_USI_Common_On")]
        public bool localTransferEnabled = true;

        // Info about the module in the Editor part list
        public override string GetInfo()
        {
            return Localizer.Format("#LOC_USI_Tools_Info_Warehouse");
        }
    }
}
