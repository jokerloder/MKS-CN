namespace USITools
{
    
    [KSPModule("#LOC_USI_Module_InertialDampener")]
    
    public class USI_InertialDampener : PartModule
    {
        [KSPField(isPersistant = true)]
        public bool isActive = false;

        #region KSP actions and events
        [KSPAction(guiName = "#LOC_USI_Tools_Tether_Disable")]
        public void DisableDampenAction(KSPActionParam param)
        {
            if (isActive)
            {
                ToggleDampen(false);
            }
        }

        [KSPAction(guiName = "#LOC_USI_Tools_Tether_Enable")]
        public void EnableDampenAction(KSPActionParam param)
        {
            if (!isActive)
            {
                ToggleDampen(true);
            }
        }

        [KSPAction(guiName = "#LOC_USI_Tools_Tether_Toggle")]
        public void ToggleDampenAction(KSPActionParam param)
        {
            ToggleDampen(!isActive);
        }

        [KSPEvent(
            guiName = "#LOC_USI_Tools_Tether_Status",
            guiActive = true,
            externalToEVAOnly = true,
            guiActiveEditor = false,
            active = true,
            guiActiveUnfocused = true,
            unfocusedRange = 3.0f)]
        public void ToggleDampenEvent()
        {
            ToggleDampen(!isActive);
        }
        #endregion

        public override void OnStart(StartState state)
        {
            base.OnStart(state);

            if (!HighLogic.LoadedSceneIsFlight)
                return;

            SetActive(isActive);

            SyncDampeners();
            ModuleStabilization.onStabilizationToggle
                .Fire(part.vessel, isActive, false);
        }

        public void SetActive(bool isActive)
        {
            this.isActive = isActive;

            Events[nameof(ToggleDampenEvent)].guiName
                = $"Ground tether: {(isActive ? "On" : "Off")}";
            MonoUtilities.RefreshContextWindows(part);
        }

        private void SyncDampeners()
        {
            var dampeners = vessel.FindPartModulesImplementing<USI_InertialDampener>();
            for (int i = 0; i < dampeners.Count; ++i)
            {
                dampeners[i].SetActive(isActive);
            }
        }

        private void ToggleDampen(bool isActive)
        {
            SetActive(isActive);

            ModuleStabilization.onStabilizationToggle
                .Fire(part.vessel, isActive, true);
            SyncDampeners();
        }
    }
}
