using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Slowbern.BuildSystem.Core
{
    public class SlowbernBuildWindow : EditorWindow
    {
        private CoreBuildConfiguration config;
        private Vector2 scrollPos;
        private BuildProcessor buildProcessor;
        private bool isBuilding = false;
        private string buildLog = "";
        private Vector2 logScrollPos;

        [MenuItem("Tools/Slowbern/Build System")]
        public static void ShowWindow()
        {
            var window = GetWindow<SlowbernBuildWindow>("Slowbern Build System");
            window.minSize = new Vector2(600, 400);
            window.Show();
        }

        private void OnEnable()
        {
            LoadOrCreateConfig();
            buildProcessor = new BuildProcessor();
        }

        private void LoadOrCreateConfig()
        {
            string[] guids = AssetDatabase.FindAssets("t:CoreBuildConfiguration");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                config = AssetDatabase.LoadAssetAtPath<CoreBuildConfiguration>(path);
            }
            
            if (config == null)
            {
                config = CreateInstance<CoreBuildConfiguration>();
                string configPath = "Assets/SlowbernBuildConfig.asset";
                AssetDatabase.CreateAsset(config, configPath);
                AssetDatabase.SaveAssets();
            }
        }

        private void OnGUI()
        {
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            DrawHeader();
            EditorGUILayout.Space(10);
            
            if (config != null)
            {
                DrawConfiguration();
                EditorGUILayout.Space(10);
                DrawBuildOptions();
                EditorGUILayout.Space(10);
                DrawBuildButton();
                EditorGUILayout.Space(10);
                DrawBuildLog();
            }
            else
            {
                EditorGUILayout.HelpBox("Configuration not found. Please create a CoreBuildConfiguration asset.", MessageType.Warning);
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawHeader()
        {
            EditorGUILayout.LabelField("Slowbern Build System - Core", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Free Unity build automation foundation", EditorStyles.miniLabel);
        }

        private void DrawConfiguration()
        {
            EditorGUILayout.LabelField("Configuration", EditorStyles.boldLabel);
            
            EditorGUI.BeginChangeCheck();
            {
                config.gameName = EditorGUILayout.TextField("Game Name", config.gameName);
                config.version = EditorGUILayout.TextField("Version", config.version);
                config.outputDirectory = EditorGUILayout.TextField("Output Directory", config.outputDirectory);
                
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField("Build Targets", EditorStyles.boldLabel);
                
                // Draw build target toggles
                for (int i = 0; i < config.buildTargets.Length; i++)
                {
                    var target = config.buildTargets[i];
                    EditorGUILayout.BeginHorizontal();
                    target.enabled = EditorGUILayout.Toggle(target.platform.ToString(), target.enabled);
                    target.buildSteam = EditorGUILayout.Toggle("Steam", target.buildSteam);
                    target.buildNonSteam = EditorGUILayout.Toggle("Non-Steam", target.buildNonSteam);
                    EditorGUILayout.EndHorizontal();
                    config.buildTargets[i] = target;
                }
            }
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(config);
                AssetDatabase.SaveAssets();
            }
        }

        private void DrawBuildOptions()
        {
            EditorGUILayout.LabelField("Build Options", EditorStyles.boldLabel);
            
            config.buildSteamVariants = EditorGUILayout.Toggle("Build Steam Variants", config.buildSteamVariants);
            config.buildNonSteamVariants = EditorGUILayout.Toggle("Build Non-Steam Variants", config.buildNonSteamVariants);
            config.compressBuilds = EditorGUILayout.Toggle("Compress Builds", config.compressBuilds);
            config.validateBuilds = EditorGUILayout.Toggle("Validate Builds", config.validateBuilds);
        }

        private void DrawBuildButton()
        {
            EditorGUILayout.LabelField("Build Actions", EditorStyles.boldLabel);
            
            EditorGUI.BeginDisabledGroup(isBuilding);
            {
                if (GUILayout.Button("Start Build", GUILayout.Height(30)))
                {
                    StartBuild();
                }
            }
            EditorGUI.EndDisabledGroup();
            
            if (isBuilding)
            {
                if (GUILayout.Button("Cancel Build", GUILayout.Height(20)))
                {
                    CancelBuild();
                }
                
                // Draw progress bar
                if (buildProcessor != null)
                {
                    float progress = buildProcessor.GetProgress();
                    EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(), progress, $"Building... {progress:P0}");
                }
            }
        }

        private void DrawBuildLog()
        {
            EditorGUILayout.LabelField("Build Log", EditorStyles.boldLabel);
            
            if (!string.IsNullOrEmpty(buildLog))
            {
                logScrollPos = EditorGUILayout.BeginScrollView(logScrollPos, GUILayout.Height(150));
                EditorGUILayout.TextArea(buildLog, GUILayout.ExpandHeight(true));
                EditorGUILayout.EndScrollView();
                
                if (GUILayout.Button("Clear Log"))
                {
                    buildLog = "";
                }
            }
        }

        private void StartBuild()
        {
            if (config == null)
            {
                EditorUtility.DisplayDialog("Error", "Configuration not found", "OK");
                return;
            }

            isBuilding = true;
            buildLog = "Starting build process...\n";
            
            // Start async build process
            buildProcessor.StartBuild(config, OnBuildProgress, OnBuildComplete, OnBuildError);
        }

        private void CancelBuild()
        {
            if (buildProcessor != null)
            {
                buildProcessor.CancelBuild();
            }
            isBuilding = false;
            buildLog += "Build cancelled.\n";
        }

        private void OnBuildProgress(string message, float progress)
        {
            buildLog += $"{message}\n";
            Repaint();
        }

        private void OnBuildComplete(bool success)
        {
            isBuilding = false;
            if (success)
            {
                buildLog += "Build completed successfully!\n";
                EditorUtility.DisplayDialog("Success", "Build completed successfully!", "OK");
            }
            else
            {
                buildLog += "Build completed with errors.\n";
            }
            Repaint();
        }

        private void OnBuildError(string error)
        {
            isBuilding = false;
            buildLog += $"ERROR: {error}\n";
            EditorUtility.DisplayDialog("Build Error", error, "OK");
            Repaint();
        }
    }
}
