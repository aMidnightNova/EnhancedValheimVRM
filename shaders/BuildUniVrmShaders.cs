using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// builds the shader bundle EnhancedValheimVRM loads as UniVRM.shaders, from the UniVRM packages in this project.
// the shaders get built for Direct3D11 for windows and proton, plus Vulkan and OpenGL Core for native linux
public static class BuildUniVrmShaders
{
    private const string Output = "ShaderBundle";
    private const BuildTarget Target = BuildTarget.StandaloneWindows64;

    private static readonly GraphicsDeviceType[] GraphicsApis =
    {
        GraphicsDeviceType.Direct3D11, GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLCore
    };

    [MenuItem("Tools/Build UniVRM shader bundle")]
    public static void Build()
    {
        Directory.CreateDirectory(Output);
        var bundle = new AssetBundleBuild
        {
            assetBundleName = "univrm_v131",
            assetNames = new[]
            {
                "Packages/com.vrmc.univrm/MToon/Shaders/MToon.shader",
                "Packages/com.vrmc.vrm/MToon10/Shaders/vrmc_materials_mtoon.shader",
                "Packages/com.vrmc.gltf/UniUnlit/Shaders/UniUnlit.shader",
                "Packages/com.vrmc.gltf/Resources/UniGLTF/NormalMapExporter.shader",
                "Packages/com.vrmc.gltf/Resources/UniGLTF/StandardMapExporter.shader",
                "Packages/com.vrmc.gltf/Resources/UniGLTF/StandardMapImporter.shader"
            }
        };
        // unity only builds shaders for the graphics apis in the windows player settings, so those get swapped
        // to ours for the build and put back after so the project isnt changed
        var useDefault = PlayerSettings.GetUseDefaultGraphicsAPIs(Target);
        var projectApis = PlayerSettings.GetGraphicsAPIs(Target);
        PlayerSettings.SetUseDefaultGraphicsAPIs(Target, false);
        PlayerSettings.SetGraphicsAPIs(Target, GraphicsApis);
        AssetBundleManifest manifest;
        try
        {
            manifest = BuildPipeline.BuildAssetBundles(Output,
                new[] { bundle },
                BuildAssetBundleOptions.None,
                Target);
        }
        finally
        {
            PlayerSettings.SetGraphicsAPIs(Target, projectApis);
            PlayerSettings.SetUseDefaultGraphicsAPIs(Target, useDefault);
        }

        if (manifest == null)
            Debug.LogError("Shader bundle build failed, see the errors above");
        else
            Debug.Log("Shader bundle built: " + Path.GetFullPath(Path.Combine(Output, bundle.assetBundleName)));
    }
}
