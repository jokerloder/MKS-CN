using System.Text;
using KSP.Localization;
using USITools;

namespace LifeSupport
{
    [KSPModule("#LOC_USI_Module_ExtenderOption")]
    public class USILS_LifeSupportExtenderSwapOption : USI_ConverterSwapOption
    {
        [KSPField]
        public float TimeMultiplier = 1f;

        [KSPField]
        public bool AffectsPartOnly = false;

        [KSPField]
        public string RestrictedToClass = "";

        [KSPField]
        public bool AffectsHomeTimer = true;

        [KSPField]
        public bool AffectsHabTimer = true;

        public override void ApplyConverterChanges(USI_Converter converter)
        {
            UseEfficiencyBonus = false;

            converter.Addons.Add(new USILS_LifeSupportExtenderConverterAddon(converter)
            {
                TimeMultiplier = TimeMultiplier,
                AffectsPartOnly = AffectsPartOnly,
                RestrictedToClass = RestrictedToClass,
                AffectsHomeTimer = AffectsHomeTimer,
                AffectsHabTimer = AffectsHabTimer
            });

            base.ApplyConverterChanges(converter);
        }

        public override string GetInfo()
        {
            var output = new StringBuilder();
            output.AppendLine(base.GetInfo());
            output.AppendLine("延长船上坎巴拉人的可居/返家计时");
            output.AppendLine("额定乘员：" + TimeMultiplier + " 人");
            if (AffectsPartOnly)
            {
                output.AppendLine("仅影响本部件内的坎巴拉人");
            }
            if (!string.IsNullOrEmpty(RestrictedToClass))
            {
                output.AppendLine("仅对 " + RestrictedToClass + " 生效");
            }

            return output.ToString();
        }
    }
}
