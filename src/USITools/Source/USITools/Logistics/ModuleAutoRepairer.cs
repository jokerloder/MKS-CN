using System;
using KSP.Localization;

namespace USITools.Logistics
{
    [KSPModule("#LOC_USI_Tools_Module_AutoRepair")]
    public class ModuleAutoRepairer : PartModule
    {
        [KSPField]
        public float RepairRange = 2000f;
        [KSPField]
        public double RepairFrequency = 21600; //Daily
        //Look for all parts in nearby vessels and perform a maintenance action.

        private double lastCheck;

        public void FixedUpdate()
        {
            if (!HighLogic.LoadedSceneIsFlight)
                return;

            if (Math.Abs(Planetarium.GetUniversalTime() - lastCheck) < RepairFrequency)
                return;

            var engineerCount = 0;
            var cCount = part.protoModuleCrew.Count;
            for (int i = 0; i < cCount; ++i)
            {
                // TypeName 会被本地化，必须用 Config.Name 做语言无关比较
                if (part.protoModuleCrew[i].experienceTrait.Config.Name == "Engineer")
                    engineerCount++;
            }

            if (engineerCount == 0)
                return;

            lastCheck = Planetarium.GetUniversalTime();

            var nearbyVesselList = LogisticsTools.GetNearbyVessels(RepairRange, true, vessel, false);
            var vCount = nearbyVesselList.Count;
            for(int i = 0; i < vCount; ++i)
            {
                var v = nearbyVesselList[i];
                var modList = v.FindPartModulesImplementing<USI_ModuleFieldRepair>();
                var mCount = modList.Count;
                for(int x = 0; x < mCount; ++x)
                {
                    var m = modList[x];
                    m.FinalizeMaintenance("Automated Maintenance performed on " + m.part.partInfo.title);
                }
            }
        }

        // Info about the module in the Editor part list
        public override string GetInfo()
        {
            return Localizer.Format("#LOC_USI_Tools_Info_AutoRepair") + "\n\n" +
                Localizer.Format("#LOC_USI_Tools_Info_Range") + (int)RepairRange + "m\n" +
                Localizer.Format("#LOC_USI_Tools_Info_ReqEngineer");
        }
    }
}
