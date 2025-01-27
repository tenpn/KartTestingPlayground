using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


namespace KartGame

{
    [CreateAssetMenu(menuName = "KartGame/BuildSettings")]
    public class BuildSettings : ScriptableObject
    {
        public string buildName;
        public BuildType buildType;
        public string shaderType;
    }
    
    public enum BuildType
    {
        DevelopmentUncompressed,
        ReleaseGzipped,
        ReleaseUncompressed,
        Profiling,
        CpuProfiler,
        MemoryProfiler
    }
    
}