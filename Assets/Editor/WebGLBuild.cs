using UnityEditor;

namespace Underpin.SlotGame.Editor
{
    public static class WebGLBuild
    {
        [MenuItem("Build/Build WebGL")]
        public static void Build()
        {
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = "Build/WebGL",
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildPipeline.BuildPlayer(options);
        }
    }
}
