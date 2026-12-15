using System;
using KSP.Localization;

namespace Konstruction
{
    [KSPModule("#LOC_USI_Module_CounterweightModule")]
    public class ModuleCounterweight : PartModule
    {
        //Quick and hacky...
        [KSPEvent(guiActive = false, guiName = "#LOC_USI_CW_Load")]
        public void LoadBallast()
        {
            ScreenMessages.PostScreenMessage(Localizer.Format("#LOC_USI_Konstruct_Counterweight_Load"));
            res.amount = res.maxAmount;
            ToggleLoadBallast(false);
        }

        [KSPEvent(guiActive = false, guiName = "#LOC_USI_CW_Unload")]
        public void UnloadBallast()
        {
            ScreenMessages.PostScreenMessage(Localizer.Format("#LOC_USI_Konstruct_Counterweight_Unload"));
            res.amount = 0;
            ToggleLoadBallast(true);
        }

        private PartResource res;

        public override void OnStart(StartState state)
        {
             res = part.Resources[0];
            if (Math.Abs(res.amount - res.maxAmount) < ResourceUtilities.FLOAT_TOLERANCE)
            {
                ToggleLoadBallast(false);
            }
            else
            {
                ToggleLoadBallast(true);
            }
        }

        private void ToggleLoadBallast(bool isLoadable)
        {
            Events["UnloadBallast"].guiActive = !isLoadable;
            Events["LoadBallast"].guiActive = isLoadable;
            MonoUtilities.RefreshContextWindows(part);
        }
    }
}
