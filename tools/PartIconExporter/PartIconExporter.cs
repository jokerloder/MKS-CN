using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace PartIconExporter
{
    /// <summary>
    /// KSP 部件图标批量导出器（通用，不绑定任何模组）。
    ///
    /// 用法：
    ///   1. 把 PartIconExporter.dll 放到 GameData/PartIconExporter/Plugins/
    ///   2. 在 GameData/PartIconExporter/ 下建 targets.txt，每行一个部件名（可用 cfg 的 name 或文件名）
    ///      写一个 * 表示导出全部已加载部件
    ///   3. 启动 KSP，插件在 MainMenu 阶段渲染、保存、写 done.txt 后自动退出
    ///   4. 输出在 GameData/PartIconExporter/Output/*.png 和 manifest.json
    ///
    /// 渲染方式：实例化部件的 iconPrefab，保留原材质，正交相机 + 三点平行光，
    /// 输出 256x256 透明 PNG。不使用 KSP 自带 TakePartSnapshot（它会换成
    /// ScreenSpaceMask shader，导致白色/高光材质变成半透明碎片）。
    /// </summary>
    [KSPAddon(KSPAddon.Startup.MainMenu, false)]
    public class PartIconExporter : MonoBehaviour
    {
        private const int RESOLUTION = 256;
        private const int EXPORT_LAYER = 30;

        private static readonly Dictionary<string, string> Manifest = new Dictionary<string, string>();

        // ---------------------------------------------------------------- 渲染

        private static Texture2D RenderPart(AvailablePart ap, int res, string outputPath)
        {
            GameObject camGo = new GameObject("PartIconExporterCamera");
            GameObject obj = null;
            RenderTexture rt = null;
            Color prevAmbient = RenderSettings.ambientLight;
            AmbientMode prevMode = RenderSettings.ambientMode;
            bool ambientChanged = false;

            try
            {
                obj = UnityEngine.Object.Instantiate(ap.iconPrefab);
                if (obj == null)
                    throw new Exception("iconPrefab 实例化失败: " + ap.name);

                obj.SetActive(true);
                obj.transform.position = new Vector3(0f, -1000f, -250f);
                obj.transform.rotation = Quaternion.identity;
                SetLayerRecursive(obj.transform, EXPORT_LAYER);

                // 只取真实网格渲染器，避免粒子/特效把包围盒撑大
                Renderer[] all = obj.GetComponentsInChildren<Renderer>(true);
                List<Renderer> rends = new List<Renderer>();
                foreach (Renderer rd in all)
                {
                    if (rd is MeshRenderer || rd is SkinnedMeshRenderer)
                    {
                        rd.enabled = true;
                        rends.Add(rd);
                    }
                }
                if (rends.Count == 0)
                    throw new Exception("没有可渲染网格: " + ap.name);

                Bounds b = rends[0].bounds;
                for (int i = 1; i < rends.Count; i++) b.Encapsulate(rends[i].bounds);
                Vector3 center = b.center;
                float radius = Mathf.Max(b.extents.magnitude, 0.01f);

                Camera cam = camGo.AddComponent<Camera>();
                cam.enabled = false;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                cam.orthographic = true;
                cam.allowHDR = false;
                cam.cullingMask = 1 << EXPORT_LAYER;

                // 与 KSP 默认部件图标一致的观察方向（elevation 15°, azimuth 25°）
                Quaternion orbit = Quaternion.AngleAxis(25f, Vector3.up) * Quaternion.AngleAxis(15f, Vector3.right);
                Vector3 dir = orbit * Vector3.back;
                cam.transform.position = center + dir * (radius * 4f + 1f);
                cam.transform.rotation = Quaternion.LookRotation(-dir, Vector3.up);

                Vector3 right = cam.transform.right;
                Vector3 up = cam.transform.up;

                // 按相机右/上轴投影所有包围盒角点，做紧密正交取景
                float maxX = 0f, maxY = 0f;
                foreach (Renderer rd in rends)
                {
                    Bounds rb = rd.bounds;
                    for (int ix = -1; ix <= 1; ix += 2)
                    for (int iy = -1; iy <= 1; iy += 2)
                    for (int iz = -1; iz <= 1; iz += 2)
                    {
                        Vector3 corner = rb.center + new Vector3(ix * rb.extents.x, iy * rb.extents.y, iz * rb.extents.z);
                        Vector3 rel = corner - center;
                        maxX = Mathf.Max(maxX, Mathf.Abs(Vector3.Dot(rel, right)));
                        maxY = Mathf.Max(maxY, Mathf.Abs(Vector3.Dot(rel, up)));
                    }
                }
                cam.orthographicSize = Mathf.Max(maxX, maxY) * 1.08f + 0.005f;
                cam.nearClipPlane = 0.01f;
                cam.farClipPlane = radius * 10f + 10f;

                AddDirectionalLight(camGo.transform, "key",
                    (cam.transform.forward - right * 0.35f - up * 0.55f).normalized,
                    0.95f, new Color(1f, 0.97f, 0.92f));
                AddDirectionalLight(camGo.transform, "fill",
                    (cam.transform.forward + right * 0.65f + up * 0.2f).normalized,
                    0.38f, new Color(0.85f, 0.92f, 1f));
                AddDirectionalLight(camGo.transform, "rim",
                    (cam.transform.forward + up * 0.8f - right * 0.2f).normalized,
                    0.22f, Color.white);

                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.34f, 0.34f, 0.34f);
                ambientChanged = true;

                rt = RenderTexture.GetTemporary(res, res, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                Texture2D tex = new Texture2D(res, res, TextureFormat.ARGB32, false);
                tex.ReadPixels(new Rect(0, 0, res, res), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                cam.targetTexture = null;

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                File.WriteAllBytes(outputPath, tex.EncodeToPNG());
                return tex;
            }
            finally
            {
                if (ambientChanged)
                {
                    RenderSettings.ambientMode = prevMode;
                    RenderSettings.ambientLight = prevAmbient;
                }
                if (rt != null) { rt.Release(); RenderTexture.ReleaseTemporary(rt); }
                if (obj != null) UnityEngine.Object.Destroy(obj);
                UnityEngine.Object.Destroy(camGo);
            }
        }

        private static void AddDirectionalLight(Transform parent, string name, Vector3 rayDirection, float intensity, Color color)
        {
            GameObject go = new GameObject("PartIconExporter_" + name);
            go.transform.SetParent(parent, false);
            Light l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = intensity;
            l.color = color;
            go.transform.rotation = Quaternion.LookRotation(rayDirection);
        }

        private static void SetLayerRecursive(Transform t, int layer)
        {
            t.gameObject.layer = layer;
            for (int i = 0; i < t.childCount; i++) SetLayerRecursive(t.GetChild(i), layer);
        }

        // ---------------------------------------------------------------- 名称解析

        /// <summary>把 targets.txt 里的一行解析成 AvailablePart；先按精确名，再忽略分隔符。</summary>
        private static AvailablePart Resolve(string raw)
        {
            AvailablePart ap = PartLoader.getPartInfoByName(raw);
            if (ap != null) return ap;

            string want = Normalize(raw);
            foreach (AvailablePart p in PartLoader.LoadedPartsList)
            {
                if (p == null) continue;
                if (Normalize(p.name) == want) return p;
            }
            return null;
        }

        private static string Normalize(string s)
        {
            return s.Replace('_', '.').Replace('-', '.').Replace(' ', '.').ToLowerInvariant();
        }

        private static string SafeFileName(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Replace('/', '_').Replace('\\', '_');
        }

        // ---------------------------------------------------------------- 主流程

        private IEnumerator Start()
        {
            yield return null;
            yield return null;

            string root = KSPUtil.ApplicationRootPath;
            string workDir = Path.Combine(root, "GameData/PartIconExporter");
            string targetsFile = Path.Combine(workDir, "targets.txt");
            string outputDir = Path.Combine(workDir, "Output");
            string doneFile = Path.Combine(workDir, "done.txt");
            string errorFile = Path.Combine(workDir, "error.txt");

            if (File.Exists(doneFile))
            {
                Debug.Log("[PartIconExporter] done.txt 已存在，跳过");
                yield break;
            }

            Debug.Log("[PartIconExporter] begin");
            Directory.CreateDirectory(outputDir);

            // 目标列表：缺省或 * 表示全部
            List<string> targets = new List<string>();
            bool exportAll = true;
            if (File.Exists(targetsFile))
            {
                foreach (string line in File.ReadAllLines(targetsFile))
                {
                    string s = line.Trim();
                    if (s.Length == 0 || s.StartsWith("#")) continue;
                    if (s == "*") { exportAll = true; targets.Clear(); break; }
                    targets.Add(s);
                    exportAll = false;
                }
            }

            if (exportAll)
            {
                foreach (AvailablePart p in PartLoader.LoadedPartsList)
                    if (p != null) targets.Add(p.name);
            }
            Debug.Log("[PartIconExporter] 目标 " + targets.Count + " 个");

            int ok = 0, fail = 0;
            foreach (string raw in targets)
            {
                AvailablePart ap = Resolve(raw);
                if (ap == null)
                {
                    fail++;
                    Debug.LogError("[PartIconExporter] 找不到部件: " + raw);
                    continue;
                }

                string safe = SafeFileName(ap.name);
                string outPath = Path.Combine(outputDir, safe + ".png");
                try
                {
                    Texture2D tex = RenderPart(ap, RESOLUTION, outPath);
                    if (tex != null && File.Exists(outPath))
                    {
                        ok++;
                        Manifest[ap.name] = safe + ".png";
                        Debug.Log("[PartIconExporter] OK " + ap.name + " -> " + safe + ".png");
                    }
                    else
                    {
                        fail++;
                        Debug.LogError("[PartIconExporter] 渲染为空: " + ap.name);
                    }
                }
                catch (Exception ex)
                {
                    fail++;
                    Debug.LogError("[PartIconExporter] 异常 " + ap.name + " : " + ex);
                }

                yield return null;
            }

            // manifest.json：部件名 -> 文件名
            List<string> lines = new List<string>();
            lines.Add("{");
            int idx = 0;
            foreach (KeyValuePair<string, string> kv in Manifest)
            {
                idx++;
                lines.Add("  \"" + kv.Key.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\": \"" + kv.Value + "\"" + (idx < Manifest.Count ? "," : ""));
            }
            lines.Add("}");
            File.WriteAllLines(Path.Combine(outputDir, "manifest.json"), lines.ToArray());

            File.WriteAllText(doneFile, "ok=" + ok + "\nfail=" + fail + "\n");
            Debug.Log("[PartIconExporter] done ok=" + ok + " fail=" + fail);

            yield return new WaitForSeconds(1f);
            Application.Quit();
        }
    }
}
