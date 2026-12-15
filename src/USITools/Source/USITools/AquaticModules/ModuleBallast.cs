namespace USITools
{
    [KSPModule("#LOC_USI_Module_Ballast")]
    public class ModuleBallast : PartModule
    {
        [KSPField]
        public string ResourceName = "";

        [KSPField(guiName = "#LOC_USI_Tools_Ballast_Ballast", isPersistant = true, guiActive = true, guiActiveEditor = true), UI_FloatRange(stepIncrement = 1f, maxValue = 100f, minValue = 0f)]
        public float ballastPercent = 0f;

        public void FixedUpdate()
        {
            if (!HighLogic.LoadedSceneIsFlight)
                return;

            var res = part.Resources.Get(ResourceName);
            if (res == null)
                return;
            
            vessel.checkSplashed();
            if (!vessel.Splashed)
            {
                res.amount = 0f;
                return;
            }

            if (res != null)
            {
                res.amount = res.maxAmount * ballastPercent / 100f;
            }

        }


    }
}