#if UNITY_ANDROID
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build.Profile;
using UnityEngine;

namespace L4_VR_MetaXR_Basics.Editor
{
    internal sealed class MetaQuestGradleCompatibility : IPostGenerateGradleAndroidProject
    {
        private const string LabProfile = "Assets/Settings/Build Profiles/L4_MetaQuest.asset";
        private const string DemoProfile = "Assets/Settings/Build Profiles/L4_MetaQuest_Demo.asset";
        private const string CompatibilityProperty = "android.uniquePackageNames=false";
        private const string Marker = "# IRVA Lab 4 Meta XR 81.0.0 manifest compatibility";

        public int callbackOrder => int.MaxValue;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            var profile = BuildProfile.GetActiveBuildProfile();
            var profilePath = profile == null ? string.Empty : AssetDatabase.GetAssetPath(profile);
            var isLab4 = profilePath == LabProfile || profilePath == DemoProfile;
            var propertiesPath = Path.Combine(Path.GetDirectoryName(path), "gradle.properties");
            var original = File.ReadAllLines(propertiesPath);
            var properties = original.ToList();

            // Remove our previous block if Unity reuses the generated Gradle project.
            var markerIndex = properties.IndexOf(Marker);
            if (markerIndex >= 0 && markerIndex + 1 < properties.Count &&
                properties[markerIndex + 1] == CompatibilityProperty)
                properties.RemoveRange(markerIndex, 2);

            if (isLab4)
            {
                // InteractionSdk.aar and OVRPlugin.aar ship the same manifest package.
                properties.Add(Marker);
                properties.Add(CompatibilityProperty);
                Debug.Log($"[VR 04] Applied android.uniquePackageNames=false for {profile.name}.");
            }

            if (!original.SequenceEqual(properties, StringComparer.Ordinal))
                File.WriteAllLines(propertiesPath, properties);
        }
    }
}
#endif
