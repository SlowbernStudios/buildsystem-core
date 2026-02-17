using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Slowbern.BuildSystem.Core
{
    public class BuildProcessor
    {
        private CoreBuildConfiguration config;
        private bool isBuilding = false;
        private bool shouldCancel = false;
        private float currentProgress = 0f;
        
        public event Action<string, float> OnProgress;
        public event Action<bool> OnComplete;
        public event Action<string> OnError;
        
        public float GetProgress() => currentProgress;
        
        public void StartBuild(CoreBuildConfiguration config, Action<string, float> onProgress, Action<bool> onComplete, Action<string> onError)
        {
            this.config = config;
            OnProgress = onProgress;
            OnComplete = onComplete;
            OnError = onError;
            
            isBuilding = true;
            shouldCancel = false;
            currentProgress = 0f;
            
            EditorApplication.delayCall += StartBuildProcess;
        }
        
        public void CancelBuild()
        {
            shouldCancel = true;
        }
        
        private void StartBuildProcess()
        {
            EditorCoroutineUtility.StartCoroutine(BuildCoroutine());
        }
        
        private IEnumerator BuildCoroutine()
        {
            try
            {
                ReportProgress("Starting build process...", 0.01f);
                
                // Validate configuration
                if (!ValidateConfiguration())
                {
                    yield break;
                }
                
                // Prepare output directory
                if (!PrepareOutputDirectory())
                {
                    yield break;
                }
                
                // Build enabled targets
                int totalBuilds = GetTotalBuildCount();
                int completedBuilds = 0;
                
                foreach (var targetConfig in config.buildTargets)
                {
                    if (!targetConfig.enabled) continue;
                    
                    if (shouldCancel)
                    {
                        ReportError("Build cancelled by user");
                        yield break;
                    }
                    
                    // Build Steam variant
                    if (targetConfig.buildSteam && config.buildSteamVariants)
                    {
                        ReportProgress($"Building {targetConfig.platform} Steam variant...", (float)completedBuilds / totalBuilds);
                        
                        var steamBuildCoroutine = BuildPlatform(targetConfig.platform, "Steam", config.version);
                        while (steamBuildCoroutine.MoveNext())
                        {
                            if ((bool)steamBuildCoroutine.Current == false)
                            {
                                yield break;
                            }
                            yield return null;
                        }
                        
                        completedBuilds++;
                    }
                    
                    // Build Non-Steam variant
                    if (targetConfig.buildNonSteam && config.buildNonSteamVariants)
                    {
                        ReportProgress($"Building {targetConfig.platform} Non-Steam variant...", (float)completedBuilds / totalBuilds);
                        
                        var nonSteamBuildCoroutine = BuildPlatform(targetConfig.platform, "NonSteam", config.version);
                        while (nonSteamBuildCoroutine.MoveNext())
                        {
                            if ((bool)nonSteamBuildCoroutine.Current == false)
                            {
                                yield break;
                            }
                            yield return null;
                        }
                        
                        completedBuilds++;
                    }
                }
                
                // Finalize build
                ReportProgress("Finalizing build...", 0.95f);
                
                if (config.openBuildFolder)
                {
                    OpenBuildFolder();
                }
                
                ReportProgress("Build completed successfully!", 1.0f);
                OnComplete?.Invoke(true);
            }
            catch (Exception ex)
            {
                ReportError($"Build failed: {ex.Message}");
            }
            finally
            {
                isBuilding = false;
            }
        }
        
        private bool ValidateConfiguration()
        {
            if (config == null)
            {
                ReportError("Configuration is null");
                return false;
            }
            
            if (string.IsNullOrEmpty(config.gameName))
            {
                ReportError("Game name is required");
                return false;
            }
            
            if (string.IsNullOrEmpty(config.version))
            {
                ReportError("Version is required");
                return false;
            }
            
            bool hasEnabledTarget = false;
            foreach (var target in config.buildTargets)
            {
                if (target.enabled)
                {
                    hasEnabledTarget = true;
                    break;
                }
            }
            
            if (!hasEnabledTarget)
            {
                ReportError("At least one build target must be enabled");
                return false;
            }
            
            return true;
        }
        
        private bool PrepareOutputDirectory()
        {
            try
            {
                string outputPath = config.GetVersionedOutputPath();
                
                if (config.cleanOutputDirectory && Directory.Exists(outputPath))
                {
                    Directory.Delete(outputPath, true);
                }
                
                Directory.CreateDirectory(outputPath);
                return true;
            }
            catch (Exception ex)
            {
                ReportError($"Failed to prepare output directory: {ex.Message}");
                return false;
            }
        }
        
        private IEnumerator BuildPlatform(BuildTarget platform, string variant, string version)
        {
            string buildName = config.GetFormattedFileName(platform, variant, version);
            string outputPath = Path.Combine(config.GetVersionedOutputPath(), buildName);
            
            ReportProgress($"Building {buildName}...", currentProgress);
            
            // Configure build options
            var buildOptions = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = GetBuildPath(outputPath, platform, buildName),
                target = platform,
                options = BuildOptions.None
            };
            
            // Handle Steam manager toggle
            bool steamManagerToggled = false;
            if (config.enableSteamManager && variant == "Steam")
            {
                steamManagerToggled = ToggleSteamManager(true);
            }
            
            try
            {
                // Execute build
                BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
                
                if (report.summary.result == BuildResult.Succeeded)
                {
                    ReportProgress($"Successfully built {buildName}", currentProgress);
                    
                    // Create zip if enabled
                    if (config.compressBuilds)
                    {
                        var zipCoroutine = CreateBuildZip(outputPath, buildName);
                        while (zipCoroutine.MoveNext())
                        {
                            yield return null;
                        }
                    }
                    
                    // Validate build if enabled
                    if (config.validateBuilds)
                    {
                        bool isValid = ValidateBuild(outputPath, buildName, platform);
                        if (!isValid)
                        {
                            ReportError($"Build validation failed for {buildName}");
                            yield break;
                        }
                    }
                }
                else
                {
                    ReportError($"Build failed for {buildName}: {report.summary.result}");
                    yield break;
                }
            }
            finally
            {
                // Restore Steam manager state
                if (steamManagerToggled)
                {
                    ToggleSteamManager(false);
                }
            }
        }
        
        private string[] GetScenes()
        {
            var scenes = new List<string>();
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    scenes.Add(scene.path);
                }
            }
            return scenes.ToArray();
        }
        
        private string GetBuildPath(string outputPath, BuildTarget platform, string buildName)
        {
            return platform switch
            {
                BuildTarget.StandaloneWindows64 => Path.Combine(outputPath, buildName + ".exe"),
                BuildTarget.StandaloneOSX => Path.Combine(outputPath, buildName + ".app"),
                BuildTarget.StandaloneLinux64 => Path.Combine(outputPath, buildName),
                _ => Path.Combine(outputPath, buildName)
            };
        }
        
        private bool ToggleSteamManager(bool enable)
        {
            // This would implement the Steam manager toggling logic
            // For now, return true as a placeholder
            return true;
        }
        
        private IEnumerator CreateBuildZip(string buildPath, string buildName)
        {
            try
            {
                string zipPath = Path.Combine(config.GetVersionedOutputPath(), buildName + ".zip");
                
                if (File.Exists(zipPath))
                {
                    File.Delete(zipPath);
                }
                
                // Create zip file
                System.IO.Compression.ZipFile.CreateFromDirectory(buildPath, zipPath);
                
                ReportProgress($"Created zip: {buildName}.zip", currentProgress);
                yield return null;
            }
            catch (Exception ex)
            {
                ReportError($"Failed to create zip: {ex.Message}");
                yield break;
            }
        }
        
        private bool ValidateBuild(string buildPath, string buildName, BuildTarget platform)
        {
            // Basic validation - check if main executable exists
            string expectedFile = platform switch
            {
                BuildTarget.StandaloneWindows64 => Path.Combine(buildPath, buildName + ".exe"),
                BuildTarget.StandaloneOSX => Path.Combine(buildPath, buildName + ".app"),
                BuildTarget.StandaloneLinux64 => Path.Combine(buildPath, buildName),
                _ => null
            };
            
            return !string.IsNullOrEmpty(expectedFile) && File.Exists(expectedFile);
        }
        
        private void OpenBuildFolder()
        {
            string outputPath = config.GetVersionedOutputPath();
            EditorUtility.RevealInFinder(outputPath);
        }
        
        private int GetTotalBuildCount()
        {
            int count = 0;
            foreach (var target in config.buildTargets)
            {
                if (!target.enabled) continue;
                
                if (target.buildSteam && config.buildSteamVariants) count++;
                if (target.buildNonSteam && config.buildNonSteamVariants) count++;
            }
            return count;
        }
        
        private void ReportProgress(string message, float progress)
        {
            currentProgress = progress;
            OnProgress?.Invoke(message, progress);
        }
        
        private void ReportError(string error)
        {
            OnError?.Invoke(error);
            OnComplete?.Invoke(false);
        }
    }
}
