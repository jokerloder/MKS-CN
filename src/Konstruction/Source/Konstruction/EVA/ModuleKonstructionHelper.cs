using System.Text;
using KSP.Localization;
using UnityEngine;

namespace Konstruction
{
        [KSPModule("#LOC_USI_Konstruct_Module_Helper")]
public class ModuleKonstructionHelper : PartModule
    {
        [KSPField]
        public int KonstructionPoints = 0;

        public override string GetInfo()
        {
            var output = new StringBuilder();
            output.AppendLine(Localizer.Format("#LOC_USI_Konstruct_Helper_Info"));
            output.AppendLine(KonstructionPoints.ToString());
            output.AppendLine(Localizer.Format("#LOC_USI_Konstruct_Helper_Points")); return output.ToString();
        }
    }
}
