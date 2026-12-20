using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System;
using System.IO;

namespace Senja {
public class AudioSetup : AssetPostprocessor {
    void OnPreprocessAudio(){
        if(!assetPath.StartsWith("Assets/Resources/Audio/"))return;
        var imp=(AudioImporter)assetImporter;
        bool song=new FileInfo(assetPath).Length>500000;
        var cfg=imp.defaultSampleSettings;
        cfg.loadType=song?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
        cfg.compressionFormat=song?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
        cfg.quality=.66f;imp.defaultSampleSettings=cfg;
    }
}
[InitializeOnLoad] public static class Studio {
    const string scene="Assets/Scenes/Sudirman.unity", pipeline="Assets/SenjaURP.asset", renderer="Assets/SenjaRenderer.asset";
    static Studio(){ EditorApplication.delayCall+=First; }
    static void First(){
        if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=First;return;}
        if(!EditorApplication.isPlayingOrWillChangePlaymode && (!File.Exists(pipeline)||!File.Exists(scene)))Prepare();
    }
    [MenuItem("A Little Life/1  Siapkan proyek")]
    public static void Prepare(){
        var data=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(renderer);
        if(!data){
            data=ScriptableObject.CreateInstance<UniversalRendererData>();
            data.postProcessData=AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            AssetDatabase.CreateAsset(data,renderer);
        }
        var urp=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipeline);
        if(!urp){
            urp=UniversalRenderPipelineAsset.Create(data);
            urp.supportsHDR=true;urp.msaaSampleCount=2;urp.shadowDistance=30;
            AssetDatabase.CreateAsset(urp,pipeline);
        }
        GraphicsSettings.defaultRenderPipeline=urp;
        QualitySettings.renderPipeline=urp;
        if(!File.Exists(scene)){
            var stage=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            var obj=new GameObject("A Little Life");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(obj,stage);
            obj.AddComponent<CityGame>();
            EditorSceneManager.SaveScene(stage,scene);
            EditorSceneManager.CloseScene(stage,true);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
        EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
        AssetDatabase.SaveAssets();
        if(!Application.isBatchMode && !UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)
            EditorSceneManager.OpenScene(scene);
    }
    [MenuItem("A Little Life/2  Build Android APK")]
    public static void Android(){Build(BuildTarget.Android,"Builds/A-Little-Life.apk");}
    [MenuItem("A Little Life/3  Ekspor iOS")]
    public static void IOS(){Build(BuildTarget.iOS,"Builds/iOS");}
    static void Build(BuildTarget target,string path){
        if(EditorUserBuildSettings.activeBuildTarget!=target)throw new Exception("Pilih Switch Platform ke "+target+" di File > Build Profiles terlebih dahulu.");
        Prepare();Directory.CreateDirectory("Builds");
        if(target==BuildTarget.Android)EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new[]{scene},path,target,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build gagal. Periksa Console Unity.");
        Debug.Log("Selesai di "+path);
    }
}
}
