using System.Text;
using KSP.Localization;
using USITools;

namespace LifeSupport
{
    [KSPModule("#LOC_USI_Module_RecyclerOption")]
    public class USILS_LifeSupportRecyclerSwapOption : USI_ConverterSwapOption
    {
        [KSPField]
        public float CrewCapacity = 1f;

        [KSPField]
        public float RecyclePercent = 0f;

        public override void ApplyConverterChanges(USI_Converter converter)
        {
            UseEfficiencyBonus = false;

            converter.Addons.Add(new USILS_LifeSupportRecyclerConverterAddon(converter)
            {
                CrewCapacity = CrewCapacity,
                RecyclePercent = RecyclePercent
            });
            base.ApplyConverterChanges(converter);
        }

        public override string GetInfo()
        {
            var output = new StringBuilder();
            output.AppendLine(base.GetInfo());
            output.AppendLine("降低整个殖民地的补给消耗");
            output.AppendLine("回收率：" + (RecyclePercent * 100) + "%");
            output.AppendLine("影响乘员：" + CrewCapacity);

            return output.ToString();
        }
    }
}
