using System.Collections.Generic;
using System.Linq;

namespace KonstructionUI
{
    public class KonstructorResourceMetadata
    {
        public double Available { get; set; }
        /// <summary>
        /// 资源内部标识（PartResourceDefinition.name），语言无关。
        /// 查库存必须用这个，不能用显示名。
        /// </summary>
        public string ResourceName { get; private set; }
        /// <summary>
        /// 资源的本地化显示名，仅用于界面显示。
        /// </summary>
        public string Name { get; private set; }
        public double Needed { get; private set; }

        public KonstructorResourceMetadata(
            string resourceName,
            string displayName,
            double available,
            double needed)
        {
            Available = available;
            ResourceName = resourceName;
            Name = displayName;
            Needed = needed;
        }
    }

    public class KonstructorMetadata
    {
        public bool CanSpawn { get; private set; }
        public List<KonstructorResourceMetadata> Resources { get; private set; }

        public KonstructorMetadata(List<KonstructorResourceMetadata> resources)
        {
            if (resources != null)
            {
                Resources = resources;
                CanSpawn = !resources.Any(r => (r.Available - r.Needed) < 0.0001d);
            }
        }
    }
}
