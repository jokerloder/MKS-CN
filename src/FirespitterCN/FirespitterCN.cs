using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace FirespitterCN
{
    /// <summary>MKS 系列汉化 · Firespitter 运行时文本补丁</summary>
    [KSPAddon(KSPAddon.Startup.Instantly, true)]
    public class Loader : MonoBehaviour
    {
        void Awake()
        {
            try
            {
                var h = new Harmony("cn.mks.firespitter");
                h.PatchAll(Assembly.GetExecutingAssembly());
                Debug.Log("[FirespitterCN] 补丁已加载");
            }
            catch (Exception ex)
            {
                Debug.LogError("[FirespitterCN] 加载失败: " + ex);
            }
        }
    }

    internal static class FSHelper
    {
        public static Assembly FindAssembly()
        {
            var all = AssemblyLoader.loadedAssemblies;
            if (all == null)
            {
                Debug.LogError("[FirespitterCN] loadedAssemblies 为 null");
                return null;
            }
            AssemblyLoader.LoadedAssembly found = null;
            foreach (var a in all)
            {
                if (a == null || a.name == null) continue;
                if (a.name.IndexOf("Firespitter", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    found = a;
                    break;
                }
            }
            if (found == null)
            {
                var names = string.Join(", ", all.Where(a => a != null && a.name != null)
                                                 .Select(a => a.name).Take(40).ToArray());
                Debug.LogError("[FirespitterCN] 未找到 Firespitter 程序集。已加载: " + names);
                return null;
            }
            Debug.Log("[FirespitterCN] 找到程序集: " + found.name);
            return found.assembly;
        }

        public static string Translate(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s
                .Replace("Current Texture:", "当前贴图：")
                .Replace("Dry mass:", "干重：")
                .Replace("Next Cargo", "下一个货物")
                .Replace("Previous Cargo", "上一个货物")
                .Replace("Next Texture", "下一个贴图")
                .Replace("Previous Texture", "上一个贴图");
        }
    }

    [HarmonyPatch]
    public static class GetInfoPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            var asm = FSHelper.FindAssembly();
            if (asm == null)
            {
                Debug.Log("[FirespitterCN] 未找到 Firespitter 程序集");
                yield break;
            }
            foreach (var t in asm.GetTypes())
            {
                if (!t.Name.StartsWith("FS")) continue;
                MethodInfo m = null;
                try { m = t.GetMethod("GetInfo", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null); }
                catch { }
                if (m != null && m.DeclaringType == t)
                {
                    Debug.Log("[FirespitterCN] hook GetInfo: " + t.FullName);
                    yield return m;
                }
            }
        }

        static void Postfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result))
                __result = FSHelper.Translate(__result);
        }
    }

    [HarmonyPatch]
    public static class StartPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            var asm = FSHelper.FindAssembly();
            if (asm == null)
            {
                Debug.Log("[FirespitterCN] 未找到 Firespitter 程序集");
                yield break;
            }
            foreach (var t in asm.GetTypes())
            {
                if (!t.Name.StartsWith("FS")) continue;
                MethodInfo m = null;
                try { m = t.GetMethod("OnStart", BindingFlags.Public | BindingFlags.Instance, null, new[] { typeof(PartModule.StartState) }, null); }
                catch { }
                if (m != null && m.DeclaringType == t) yield return m;
            }
        }

        static void Postfix(PartModule __instance)
        {
            if (__instance == null) return;
            try
            {
                foreach (var e in __instance.Events)
                {
                    if (e.guiName == "Next Cargo") e.guiName = "下一个货物";
                    else if (e.guiName == "Previous Cargo") e.guiName = "上一个货物";
                    else if (e.guiName == "Next Texture") e.guiName = "下一个贴图";
                    else if (e.guiName == "Previous Texture") e.guiName = "上一个贴图";
                }
            }
            catch { }
        }
    }
}

