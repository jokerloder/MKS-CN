namespace LifeBoat
{
    [KSPModule("#LOC_USI_Module_StoredResource")]
    public class ModuleStoredResource : PartModule
    {
        [KSPField]
        public string ResourceName;
        [KSPField]
        public float Amount;
    }
}