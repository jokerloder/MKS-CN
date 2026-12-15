using System.Linq;
using KSP.Localization;

namespace KolonyTools
{
    [KSPModule("#LOC_USI_Module_AutoJettisonTank")]
    public class ModuleAutoJettisonTank : PartModule
    {
        [KSPField] 
        public string ResourceName = "Dirt";

        public void FixedUpdate()
        {
            if (!HighLogic.LoadedSceneIsFlight)
                return;

            if (vessel.orbit.PeA > ResourceUtilities.FLOAT_TOLERANCE)
            {
                var res = part.Resources.Get(ResourceName);
                if(res != null)
                {
                    if (res.amount > 0)
                    {
                        var msg = Localizer.Format("#LOC_USI_Jettison_Prefix") + res.amount + Localizer.Format("#LOC_USI_Jettison_Mid") + res.resourceName;
                        ScreenMessages.PostScreenMessage(msg, 5f, ScreenMessageStyle.UPPER_CENTER);
                        res.amount = 0;
                    }
                }
            }
        }
    }
}