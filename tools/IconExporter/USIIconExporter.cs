using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace USIIconExporter
{
    /// <summary>
    /// One-shot plugin: reads GameData/USIIconExport/targets.txt, renders missing
    /// part icons with KSP's own CraftThumbnail.TakePartSnapshot, then quits.
    /// </summary>
    [KSPAddon(KSPAddon.Startup.MainMenu, false)]
    public class Exporter : MonoBehaviour
    {
        /// <summary>
        /// Renders ap.iconPrefab with its original materials (no ScreenSpaceMask shader swap),
        /// using an orthographic camera and simple three-point lighting.
        /// </summary>
        private static Texture2D RenderPlain(AvailablePart ap, int res, string outputPath)
        {
            GameObject camGo = new GameObject("USIIconExportCamera");
            GameObject obj = null;
            RenderTexture rt = null;
            Color prevAmbient = RenderSettings.ambientLight;
            AmbientMode prevMode = RenderSettings.ambientMode;
            bool changedAmbient = false;
            try
            {
                obj = UnityEngine.Object.Instantiate(ap.iconPrefab);
                if (obj == null)
                    throw new Exception("iconPrefab instantiate failed: " + ap.name);
                obj.SetActive(true);
                obj.transform.position = new Vector3(0f, -1000f, -250f);
                obj.transform.rotation = Quaternion.identity;
                SetLayerRecursive(obj.transform, 30);

                Renderer[] allRends = obj.GetComponentsInChildren<Renderer>(true);
                List<Renderer> rends = new List<Renderer>();
                foreach (Renderer rd in allRends)
                {
                    if (rd is MeshRenderer || rd is SkinnedMeshRenderer)
                    {
                        rd.enabled = true;
                        rends.Add(rd);
                    }
                }
                bool hasBounds = false;
                Bounds b = new Bounds(Vector3.zero, Vector3.zero);
                foreach (Renderer rd in rends)
                {
                    if (rd == null) continue;
                    if (!hasBounds) { b = rd.bounds; hasBounds = true; }
                    else b.Encapsulate(rd.bounds);
                }
                if (!hasBounds) throw new Exception("no renderers: " + ap.name);

                Vector3 center = b.center;
                float radius = Mathf.Max(b.extents.magnitude, 0.01f);

                Camera cam = camGo.AddComponent<Camera>();
                cam.enabled = false;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                cam.orthographic = true;
                cam.allowHDR = false;
                cam.cullingMask = 1 << 30;

                // KSP's default part-icon direction (elevation 15, azimuth 25) with a straight look-at.
                Quaternion orbit = Quaternion.AngleAxis(25f, Vector3.up) * Quaternion.AngleAxis(15f, Vector3.right);
                Vector3 dir = orbit * Vector3.back;
                cam.transform.position = center + dir * (radius * 4f + 1f);
                cam.transform.rotation = Quaternion.LookRotation(-dir, Vector3.up);
                Vector3 right = cam.transform.right;
                Vector3 up = cam.transform.up;

                // Tight orthographic fit: project all renderer corners onto camera right/up axes.
                float maxX = 0f, maxY = 0f;
                foreach (Renderer rd in rends)
                {
                    if (rd == null) continue;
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

                // Simple three-point directional lighting.
                CreateDirectionalLight(camGo.transform, "key", (cam.transform.forward - right * 0.35f - up * 0.55f).normalized, 0.95f, new Color(1f, 0.97f, 0.92f));
                CreateDirectionalLight(camGo.transform, "fill", (cam.transform.forward + right * 0.65f + up * 0.2f).normalized, 0.38f, new Color(0.85f, 0.92f, 1f));
                CreateDirectionalLight(camGo.transform, "rim", (cam.transform.forward + up * 0.8f - right * 0.2f).normalized, 0.22f, Color.white);

                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.34f, 0.34f, 0.34f);
                changedAmbient = true;

                rt = RenderTexture.GetTemporary(res, res, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                Texture2D tex = new Texture2D(res, res, TextureFormat.ARGB32, false);
                tex.ReadPixels(new Rect(0, 0, res, res), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                cam.targetTexture = null;
                File.WriteAllBytes(outputPath, tex.EncodeToPNG());
                return tex;
            }
            finally
            {
                if (changedAmbient)
                {
                    RenderSettings.ambientMode = prevMode;
                    RenderSettings.ambientLight = prevAmbient;
                }
                if (rt != null) { rt.Release(); RenderTexture.ReleaseTemporary(rt); }
                if (obj != null) UnityEngine.Object.Destroy(obj);
                UnityEngine.Object.Destroy(camGo);
            }
        }

        private static void CreateDirectionalLight(Transform parent, string name, Vector3 rayDirection, float intensity, Color color)
        {
            GameObject go = new GameObject("USIIconExport_" + name);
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

        private IEnumerator Start()
        {
            yield return null;
            yield return null;

            string root = KSPUtil.ApplicationRootPath;
            string exportRoot = Path.Combine(root, "GameData/USIIconExport");
            string targetsFile = Path.Combine(exportRoot, "targets.txt");
            string doneFile = Path.Combine(exportRoot, "done.txt");
            string errFile = Path.Combine(exportRoot, "error.txt");

            if (File.Exists(doneFile))
            {
                Debug.Log("[USIIconExport] already done, skip");
                yield break;
            }

            Debug.Log("[USIIconExport] begin");
            int ok = 0, fail = 0;
            if (!File.Exists(targetsFile))
            {
                File.WriteAllText(errFile, "targets.txt not found: " + targetsFile);
                Debug.LogError("[USIIconExport] targets.txt not found");
                yield return new WaitForSeconds(1f);
                Application.Quit();
                yield break;
            }

            // Dump every loaded part name so targets can be reconciled with KSP's registry.
            List<string> loadedNames = new List<string>();
            foreach (AvailablePart loaded in PartLoader.LoadedPartsList)
            {
                if (loaded != null && !string.IsNullOrEmpty(loaded.name)) loadedNames.Add(loaded.name);
            }
            loadedNames.Sort(StringComparer.OrdinalIgnoreCase);
            File.WriteAllLines(Path.Combine(exportRoot, "loaded_parts.txt"), loadedNames.ToArray());
            Debug.Log("[USIIconExport] loaded parts=" + loadedNames.Count);

            Directory.CreateDirectory(Path.Combine(exportRoot, "Parts/@thumbs"));

            // CraftThumbnail.TakePartSnapshot touches this singleton.
            // A disabled component gives us a valid instance without running Start().
            GameObject invGo = new GameObject("USIIconExportInventory");
            UIPartActionControllerInventory inv = invGo.AddComponent<UIPartActionControllerInventory>();
            inv.enabled = false;

            string[] targets = File.ReadAllLines(targetsFile);
            foreach (string raw in targets)
            {
                string name = raw.Trim();
                if (name.Length == 0 || name.StartsWith("#")) continue;

                AvailablePart ap = PartLoader.getPartInfoByName(name);
                if (ap == null)
                {
                    fail++;
                    Debug.LogError("[USIIconExport] part not found: " + name);
                    continue;
                }

                try
                {
                    string fullFileName = Path.Combine(exportRoot, "Parts/@thumbs/" + name + "_icon.png");
                    Texture2D tex = RenderPlain(ap, 256, fullFileName);
                    if (tex != null && File.Exists(fullFileName))
                    {
                        ok++;
                        Debug.Log("[USIIconExport] OK " + name + " -> " + fullFileName);
                    }
                    else
                    {
                        fail++;
                        Debug.LogError("[USIIconExport] NULL " + name);
                    }
                }
                catch (Exception ex)
                {
                    fail++;
                    Debug.LogError("[USIIconExport] EX " + name + " : " + ex);
                }

                yield return null;
            }

            File.WriteAllText(doneFile, "ok=" + ok + "\nfail=" + fail + "\n");
            Debug.Log("[USIIconExport] done ok=" + ok + " fail=" + fail);

            yield return new WaitForSeconds(1f);
            Application.Quit();
        }
    }
}
