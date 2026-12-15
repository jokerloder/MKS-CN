using System;
using KSP.Localization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Experience;

namespace KolonyTools.Experience
{
    public class ScienceBoost : ExperienceEffect
    {
        public ScienceBoost(ExperienceTrait parent) : base(parent)
        {
        }

        public ScienceBoost(ExperienceTrait parent, float[] modifiers) : base(parent, modifiers)
        {
        }

        protected override float GetDefaultValue()
        {
            return 0f;
        }

        protected override string GetDescription()
        {
            return Localizer.Format("#LOC_USI_Tools_Skill_Science");
        }
    }
}
