using System;
using System.Collections;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace NOMissionDumper
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.noms.missiondumper";
        public const string PluginName = "NOMissionDumper";
        public const string PluginVersion = "1.0.0";

        // Resources subfolders the game loads built-in missions from
        // (from MissionGroup.cs: DefaultMission, Tutorials, Missions)
        private static readonly string[] ResourcePaths = { "DefaultMission", "Tutorials", "Missions" };

        // Output directory: BepInEx/dumped_missions/
        private static readonly string OutDir =
            Path.Combine(Paths.PluginPath, "..", "dumped_missions");

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo($"{PluginName} v{PluginVersion} loaded");
            // Defer dump until Unity is fully up (Resources should be available immediately,
            // but wait one frame to be safe).
            StartCoroutine(DumpAfterDelay());
        }

        private IEnumerator DumpAfterDelay()
        {
            yield return null; // wait one frame
            try
            {
                DumpAll();
            }
            catch (Exception ex)
            {
                Log.LogError($"Dump failed: {ex}");
            }
        }

        private void DumpAll()
        {
            string absOutDir = Path.GetFullPath(OutDir);
            Directory.CreateDirectory(absOutDir);
            Log.LogInfo($"Dumping to: {absOutDir}");

            int totalCount = 0;
            foreach (string path in ResourcePaths)
            {
                int n = DumpGroup(path, absOutDir);
                totalCount += n;
            }
            Log.LogInfo($"Done. Dumped {totalCount} mission files total.");
        }

        private int DumpGroup(string resourcePath, string outRoot)
        {
            // Mirror MissionGroup.ResourceGroup load:
            //   assets = Resources.LoadAll<TextAsset>(path);
            TextAsset[] assets = Resources.LoadAll<TextAsset>(resourcePath);
            if (assets == null || assets.Length == 0)
            {
                Log.LogWarning($"  [{resourcePath}] no TextAssets found");
                return 0;
            }

            string subDir = Path.Combine(outRoot, SanitizeFileName(resourcePath));
            Directory.CreateDirectory(subDir);

            int count = 0;
            foreach (TextAsset asset in assets)
            {
                if (asset == null) continue;
                string safeName = SanitizeFileName(asset.name);
                string outPath = Path.Combine(subDir, safeName + ".json");
                try
                {
                    // Byte-exact dump: write TextAsset.text as-is
                    File.WriteAllText(outPath, asset.text);
                    count++;
                }
                catch (Exception ex)
                {
                    Log.LogError($"  Failed to write {outPath}: {ex.Message}");
                }
            }
            Log.LogInfo($"  [{resourcePath}] dumped {count} files");
            return count;
        }

        private static string SanitizeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            return name;
        }
    }
}
