using System;
using System.Collections.Generic;
using KSP.Localization;

namespace USITools.Helpers
{
    public static class ResourceHelpers
    {
        /// <summary>
        /// Convert a comma-separated list of resource value pairs into a list of <see cref="ResourceRatio"/>.
        /// </summary>
        /// <param name="serializedResourceRatios">Comma-separated list of key,value pairs (ex. MaterialKits,200,SpecializedParts,20)</param>
        /// <returns></returns>
        public static List<ResourceRatio> DeserializeResourceRatios(string serializedResourceRatios)
        {
            var tokens = serializedResourceRatios.Split(',');
            if (tokens.Length % 2 != 0)
            {
                throw new Exception($"Invalid resource string '{serializedResourceRatios}'");
            }

            var resources = new List<ResourceRatio>();
            for (int i = 0; i < tokens.Length; i += 2)
            {
                var sanitizedResourceName = tokens[i].Trim();
                var sanitizedAmount = tokens[i + 1].Trim();
                if (double.TryParse(sanitizedResourceName, out _))
                {
                    throw new Exception($"Resource pair {tokens[i]},{tokens[i + 1]} is invalid. (expected ResourceName,Amount)");
                }
                if (!double.TryParse(sanitizedAmount, out double amount))
                {
                    throw new Exception($"Resource pair {tokens[i]},{tokens[i + 1]} is invalid. (expected ResourceName,Amount)");
                }
                resources.Add(new ResourceRatio(sanitizedResourceName, amount, false));
            }

            return resources;
        }

        // ===== 资源显示名中文化 =====
        //
        // 背景：USITools 的转换器界面（AbstractSwapOption.GetInfo / AbstractDeployModule）
        // 直接把 resource.ResourceName 拼进显示串，这些英文资源名同时被用作索引和判断依据，
        // 不能改；所以在这里补一层「资源英文名 -> #LOC 键」的映射，
        // 由 GetZH_CN 转交 Localizer.Format 返回中文，找不到就退回原名。
        //
        // 本表由 2024-12-18 编译的 USITools.dll 还原而来，共 40 条。
        // 其中 #LOC_CRP_* 的键由 CommunityResourcePack 的 Localization 提供。
        static readonly Dictionary<string, string> ZH_CNDictionary = new Dictionary<string, string>
        {
            // KSP 原版资源，CRP 没有它的 DisplayName 键，用 USI 自己的字典
            { "ElectricCharge",     "#LOC_USI_ElectricCharge" },

            { "Hydrates",           "#LOC_CRP_Hydrates_DisplayName" },
            { "Gypsum",             "#LOC_CRP_Gypsum_DisplayName" },
            { "IntakeLqd",          "#LOC_CRP_IntakeLqd_DisplayName" },
            { "ColonySupplies",     "#LOC_CRP_ColonySupplies_DisplayName" },
            { "Lead",               "#LOC_CRP_Lead_DisplayName" },
            { "CarbonDioxide",      "#LOC_CRP_CarbonDioxide_DisplayName" },
            { "Chemicals",          "#LOC_CRP_Chemicals_DisplayName" },
            { "Dirt",               "#LOC_CRP_Dirt_DisplayName" },
            { "ExoticMinerals",     "#LOC_CRP_ExoticMinerals_DisplayName" },
            { "Food",               "#LOC_CRP_Food_DisplayName" },
            { "Fertilizer",         "#LOC_CRP_Fertilizer_DisplayName" },
            { "Supplies",           "#LOC_CRP_Supplies_DisplayName" },
            { "Mulch",              "#LOC_CRP_Mulch_DisplayName" },
            { "Machinery",          "#LOC_CRP_Machinery_DisplayName" },
            { "SpecializedParts",   "#LOC_CRP_SpecializedParts_DisplayName" },
            { "Recyclables",        "#LOC_CRP_Recyclables_DisplayName" },
            { "Silicates",          "#LOC_CRP_Silicates_DisplayName" },
            { "Hydrogen",           "#LOC_CRP_Hydrogen_DisplayName" },
            { "Karbonite",          "#LOC_CRP_Karbonite_DisplayName" },
            { "Karborundum",        "#LOC_CRP_Karborundum_DisplayName" },
            { "LqdCO2",             "#LOC_CRP_LqdCO2_DisplayName" },
            { "LqdCO",              "#LOC_CRP_LqdCO_DisplayName" },
            { "MaterialKits",       "#LOC_CRP_MaterialKits_DisplayName" },
            { "Metals",             "#LOC_CRP_Metals_DisplayName" },
            { "Minerals",           "#LOC_CRP_Minerals_DisplayName" },
            { "MetallicOre",        "#LOC_CRP_MetallicOre_DisplayName" },
            { "Organics",           "#LOC_CRP_Organics_DisplayName" },
            { "Oxygen",             "#LOC_CRP_Oxygen_DisplayName" },
            { "Polymers",           "#LOC_CRP_Polymers_DisplayName" },
            { "RareMetals",         "#LOC_CRP_RareMetals_DisplayName" },
            { "RefinedExotics",     "#LOC_CRP_RefinedExotics_DisplayName" },
            { "Rock",               "#LOC_CRP_Rock_DisplayName" },
            { "RocketParts",        "#LOC_CRP_RocketParts_DisplayName" },
            { "SpareParts",         "#LOC_CRP_SpareParts_DisplayName" },

            // 注意：CRP 的键是单数 #LOC_CRP_Substrate_DisplayName，
            // 这一条沿用当年的复数写法，会显示成 #LOC_CRP_Substrates_DisplayName 原文。
            { "Substrate",          "#LOC_CRP_Substrates_DisplayName" },

            { "Uraninite",          "#LOC_CRP_Uraninite_DisplayName" },
            { "Waste",              "#LOC_CRP_Waste_DisplayName" },

            // 注意：CRP 没有 WastePlants 这个资源（只有 Waste / WasteWater / WasteHeat），
            // 这个键在 CRP 字典里查不到，需要在 USITools 的 zh-cn.cfg 里自行补充。
            { "WastePlants",        "#LOC_CRP_WastePlants_DisplayName" },

            { "Water",              "#LOC_CRP_Water_DisplayName" },
            { "DepletedFuel",       "#LOC_CRP_DepletedFuel_DisplayName" },
        };

        /// <summary>
        /// 把资源英文名转成当前语言下的显示名。
        /// 只在中文环境下转换；非中文语言或表中未收录的资源原样返回。
        /// </summary>
        public static string GetZH_CN(string str)
        {
            if(string.IsNullOrEmpty(str))
                return str;

            var lang = Localizer.CurrentLanguage;
            if(string.IsNullOrEmpty(lang)
               || !lang.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
                return str;

            // 1) 优先查自定义词典
            string locKey;
            if(ZH_CNDictionary.TryGetValue(str, out locKey))
            {
                var localized = Localizer.Format(locKey);
                if(!string.IsNullOrEmpty(localized) && localized[0] != '#')
                    return localized;
            }

            // 2) 回退到资源定义自身的显示名（CRP 已本地化）
            try
            {
                var def = PartResourceLibrary.Instance != null
                    ? PartResourceLibrary.Instance.GetDefinition(str)
                    : null;
                if(def != null
                   && !string.IsNullOrEmpty(def.displayName)
                   && def.displayName != str)
                    return def.displayName;
            }
            catch { }

            return str;
        }
    }
}
