using System.Text;
using KSP.Localization;
using USITools;

namespace LifeSupport
{
    [KSPModule("#LOC_USI_Module_HabitationOption")]
    public class USILS_HabitationSwapOption : USI_ConverterSwapOption
    {
        [KSPField]
        public double BaseKerbalMonths = 1;

        [KSPField]
        public double CrewCapacity = 10;

        [KSPField]
        public double BaseHabMultiplier = 0;

        public override void ApplyConverterChanges(USI_Converter converter)
        {
            UseEfficiencyBonus = false;

            converter.Addons.Add(new USILS_HabitationConverterAddon(converter)
            {
                BaseHabMultiplier = BaseHabMultiplier,
                BaseKerbalMonths = BaseKerbalMonths,
                CrewCapacity = CrewCapacity
            });

            base.ApplyConverterChanges(converter);
        }

        public override string GetInfo()
        {
            var output = new StringBuilder();
            output.AppendLine();
            output.AppendLine(base.GetInfo());
            output.AppendLine("乘员月数：" + (BaseKerbalMonths + part.CrewCapacity));
            output.AppendLine("影响乘员：" + CrewCapacity);
            output.AppendLine("可居倍率：" + BaseHabMultiplier);

            return output.ToString();
        }
    }
}
