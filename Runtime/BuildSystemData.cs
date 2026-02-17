using System;
using UnityEngine;

namespace Slowbern.BuildSystem.Core
{
    [Serializable]
    public class BuildData
    {
        public string gameName;
        public string version;
        public BuildTarget platform;
        public string variant; // "Steam" or "NonSteam"
        public string buildPath;
        public DateTime buildTime;
        public bool succeeded;
        public string errorMessage;
        public long buildSize;
        
        public BuildData()
        {
            buildTime = DateTime.Now;
        }
        
        public string GetDisplayName()
        {
            return $"{gameName} {platform} {variant} v{version}";
        }
        
        public string GetBuildDuration()
        {
            return buildTime.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
    
    [Serializable]
    public class BuildHistory
    {
        public BuildData[] builds = new BuildData[0];
        public int maxHistorySize = 50;
        
        public void AddBuild(BuildData build)
        {
            // Add new build to the beginning
            var newBuilds = new BuildData[Math.Min(builds.Length + 1, maxHistorySize)];
            newBuilds[0] = build;
            
            // Copy existing builds (shifted)
            for (int i = 0; i < newBuilds.Length - 1 && i < builds.Length; i++)
            {
                newBuilds[i + 1] = builds[i];
            }
            
            builds = newBuilds;
        }
        
        public BuildData[] GetRecentBuilds(int count = 10)
        {
            var result = new BuildData[Math.Min(count, builds.Length)];
            Array.Copy(builds, result, result.Length);
            return result;
        }
        
        public BuildData GetLastSuccessfulBuild(BuildTarget platform, string variant)
        {
            foreach (var build in builds)
            {
                if (build.platform == platform && build.variant == variant && build.succeeded)
                {
                    return build;
                }
            }
            return null;
        }
    }
}
