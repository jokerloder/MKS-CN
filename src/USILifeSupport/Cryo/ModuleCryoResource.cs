namespace LifeSupport.Cryo
{
    [KSPModule("#LOC_USI_Module_CryoResource")]
    public class ModuleCryoResource : PartModule
    {
        [KSPField]
        public string ResourceName;
        [KSPField]
        public double ResourceQty;
    }
}
