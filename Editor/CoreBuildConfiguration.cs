using System;
using UnityEngine;
using UnityEditor;

namespace Slowbern.BuildSystem.Core
{
    [CreateAssetMenu(fileName = "SlowbernCoreConfig", menuName = "Slowbern/Core Build Configuration")]
    public class CoreBuildConfiguration : ScriptableObject
    {
        [Header("Basic Settings")]
        public string gameName = "My Game";
        public string version = "1.0.0";
        public string outputDirectory = "Builds";
        
        [Header("Build Options")]
        public bool buildSteamVariants = true;
        public bool buildNonSteamVariants = true;
        public bool compressBuilds = true;
        public bool validateBuilds = true;
        
        [Header("Build Targets")]
        public BuildTargetConfig[] buildTargets = new BuildTargetConfig[]
        {
            new BuildTargetConfig { platform = BuildTarget.StandaloneWindows64, enabled = true, buildSteam = true, buildNonSteam = true },
            new BuildTargetConfig { platform = BuildTarget.StandaloneOSX, enabled = true, buildSteam = true, buildNonSteam = true },
            new BuildTargetConfig { platform = BuildTarget.StandaloneLinux64, enabled = false, buildSteam = false, buildNonSteam = false }
        };
        
        [Header("Steam Settings")]
        public bool enableSteamManager = true;
        public string steamManagerPath = "SteamManager";
        public string mainMenuScene = "Assets/__MageDuel/Scenes/MainMenu.unity";
        
        [Header("File Naming")]
        public string fileNameFormat = "{Platform}_Prod_{Variant}_{Version}";
        public string zipNameFormat = "{Platform}_Prod_{Variant}_{Version}.zip";
        
        [Header("Advanced")]
        public bool enableLogging = true;
        public bool openBuildFolder = true;
        public bool cleanOutputDirectory = true;
        
        public string GetFormattedFileName(BuildTarget platform, string variant, string version)
        {
            return fileNameFormat
                .Replace("{Platform}", GetPlatformName(platform))
                .Replace("{Variant}", variant)
                .Replace("{Version}", version);
        }
        
        public string GetFormattedZipName(BuildTarget platform, string variant, string version)
        {
            return zipNameFormat
                .Replace("{Platform}", GetPlatformName(platform))
                .Replace("{Variant}", variant)
                .Replace("{Version}", version);
        }
        
        private string GetPlatformName(BuildTarget platform)
        {
            return platform switch
            {
                BuildTarget.StandaloneWindows64 => "Windows",
                BuildTarget.StandaloneOSX => "Mac",
                BuildTarget.StandaloneLinux64 => "Linux",
                _ => platform.ToString()
            };
        }
        
        public string GetOutputPath()
        {
            return Path.Combine(Application.dataPath, "..", outputDirectory);
        }
        
        public string GetVersionedOutputPath()
        {
            string outputPath = GetOutputPath();
            string dateFolder = DateTime.Now.ToString("MMddyyyy");
            return Path.Combine(outputPath, dateFolder);
        }
        
        private void OnValidate()
        {
            // Ensure at least one target is enabled
            bool hasEnabledTarget = false;
            foreach (var target in buildTargets)
            {
                if (target.enabled)
                {
                    hasEnabledTarget = true;
                    break;
                }
            }
            
            if (!hasEnabledTarget && buildTargets.Length > 0)
            {
                buildTargets[0].enabled = true;
            }
        }
    }
    
    [Serializable]
    public struct BuildTargetConfig
    {
        public BuildTarget platform;
        public bool enabled;
        public bool buildSteam;
        public bool buildNonSteam;
    }
}
